import { useState } from 'react'
import { useSearchParams } from 'react-router'
import { adminApi, type ReportParams } from '../../api/admin'
import type { ReportColumnKind, ReportResult } from '../../api/types'
import { useApi } from '../../api/useApi'
import { StatusMessage } from '../../components/StatusMessage'
import { formatPrice } from '../../utils/format'

const numberFormat = new Intl.NumberFormat('uk-UA')
const dayFormat = new Intl.DateTimeFormat('uk-UA', { day: 'numeric', month: 'short' })
const isoDay = (date: Date) => date.toISOString().slice(0, 10)
const daysAgo = (days: number) => isoDay(new Date(Date.now() - days * 86_400_000))

function formatValue(value: string | number | null, kind: ReportColumnKind) {
  if (value === null) return '—'
  if (typeof value === 'string') return kind === 'Date' ? dayFormat.format(new Date(value)) : value
  if (kind === 'Money') return formatPrice(value)
  if (kind === 'Percent') return `${(value * 100).toFixed(1)}%`
  return numberFormat.format(value)
}

export function AdminReportsPage() {
  const [params, setParams] = useSearchParams()
  const reports = useApi((signal) => adminApi.reports(signal), 'admin-reports')
  const code = params.get('report') ?? reports.data?.[0]?.code ?? ''
  const from = params.get('from') ?? daysAgo(30)
  const to = params.get('to') ?? isoDay(new Date())
  const info = reports.data?.find((r) => r.code === code)
  const query: ReportParams = info?.usesPeriod
    ? { from, to: isoDay(new Date(new Date(to).getTime() + 86_400_000)), limit: 10 }
    : {}

  const report = useApi(
    (signal) => (code ? adminApi.report(code, query, signal) : Promise.resolve(null)),
    `admin-report-${code}-${from}-${to}`,
  )
  const [downloadError, setDownloadError] = useState<string | null>(null)

  const update = (changes: Record<string, string>) => setParams({ report: code, from, to, ...changes })

  const download = async () => {
    setDownloadError(null)
    try {
      const { blob, fileName } = await adminApi.reportCsv(code, query)
      const url = URL.createObjectURL(blob)
      const link = document.createElement('a')
      link.href = url
      link.download = fileName
      link.click()
      URL.revokeObjectURL(url)
    } catch (e) {
      setDownloadError(e instanceof Error ? e.message : 'Не вдалося завантажити файл')
    }
  }

  if (!reports.data) return <StatusMessage loading={reports.loading} error={reports.error} />

  return (
    <section className="reports">
      <h1>Звіти</h1>
      <div className="status-tabs" role="tablist">
        {reports.data.map((r) => (
          <button
            key={r.code}
            type="button"
            className={r.code === code ? 'status-tabs__item status-tabs__item--active' : 'status-tabs__item'}
            onClick={() => update({ report: r.code })}
          >
            {r.title}
          </button>
        ))}
      </div>
      {info && <p className="muted">{info.description}</p>}

      <div className="stock-toolbar">
        {info?.usesPeriod && (
          <>
            <label className="field reports__date">
              <span className="field__label">З</span>
              <input
                className="input"
                type="date"
                value={from}
                max={to}
                onChange={(e) => update({ from: e.target.value })}
              />
            </label>
            <label className="field reports__date">
              <span className="field__label">По</span>
              <input
                className="input"
                type="date"
                value={to}
                min={from}
                onChange={(e) => update({ to: e.target.value })}
              />
            </label>
            <div className="reports__presets">
              {[7, 30, 90].map((days) => (
                <button
                  key={days}
                  type="button"
                  className="button button--small button--ghost"
                  onClick={() => update({ from: daysAgo(days), to: isoDay(new Date()) })}
                >
                  {days} днів
                </button>
              ))}
            </div>
          </>
        )}
        <button type="button" className="button button--small" disabled={!report.data} onClick={download}>
          ⬇ CSV
        </button>
      </div>
      {downloadError && <p className="status status--error">{downloadError}</p>}

      <StatusMessage loading={report.loading && !report.data} error={report.error} />
      {report.data && <ReportView report={report.data} />}
    </section>
  )
}

function ReportView({ report }: { report: ReportResult }) {
  return (
    <>
      {report.subtitle && <p className="muted">{report.subtitle}</p>}
      {report.summary.length > 0 && (
        <div className="stat-grid">
          {report.summary.map((s) => (
            <div key={s.label} className="card stat">
              <span className="stat__value">{formatValue(s.value, s.kind)}</span>
              <span className="stat__label">{s.label}</span>
            </div>
          ))}
        </div>
      )}
      <ReportChart report={report} />
      {report.rows.length === 0 ? (
        <p className="status">За обраний період даних немає.</p>
      ) : (
        <div className="card table-wrap">
          <table className="table">
            <thead>
              <tr>
                {report.columns.map((c) => (
                  <th key={c.key} className={c.kind === 'Text' || c.kind === 'Date' ? undefined : 'table__num'}>
                    {c.title}
                  </th>
                ))}
              </tr>
            </thead>
            <tbody>
              {report.rows.map((row, i) => (
                <tr key={i}>
                  {row.map((value, j) => {
                    const column = report.columns[j]
                    return (
                      <td
                        key={column.key}
                        className={column.kind === 'Date' ? 'table__nowrap' : column.kind === 'Text' ? undefined : 'table__num'}
                      >
                        {formatValue(value, column.kind)}
                      </td>
                    )
                  })}
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </>
  )
}

const chartConfig: Record<string, { label: string; value: string; title: string }> = {
  sales: { label: 'day', value: 'revenue', title: 'Виручка по днях' },
  'top-products': { label: 'product', value: 'quantity', title: 'Продано, шт.' },
  loyalty: { label: 'category', value: 'revenue', title: 'Виручка за категоріями клієнтів' },
}

function ReportChart({ report }: { report: ReportResult }) {
  const config = chartConfig[report.code]
  if (!config || report.rows.length === 0) return null
  const labelIndex = report.columns.findIndex((c) => c.key === config.label)
  const valueIndex = report.columns.findIndex((c) => c.key === config.value)
  const labelKind = report.columns[labelIndex].kind
  const valueKind = report.columns[valueIndex].kind
  const points = report.rows.map((r) => ({
    label: formatValue(r[labelIndex], labelKind),
    value: Number(r[valueIndex]),
  }))
  const max = Math.max(...points.map((p) => p.value), 1)

  return (
    <section className="card report-chart">
      <h2>{config.title}</h2>
      <ul className="status-bars">
        {points.map((p, i) => (
          <li key={i}>
            <span className="status-bars__label" title={p.label}>
              {p.label}
            </span>
            <span className="status-bars__track">
              <span className="status-bars__fill" style={{ width: `${(p.value / max) * 100}%` }} />
            </span>
            <span className="status-bars__count report-chart__value">{formatValue(p.value, valueKind)}</span>
          </li>
        ))}
      </ul>
    </section>
  )
}
