import type { CategoryNode } from '../../api/types'

interface Props {
  nodes: CategoryNode[]
  selectedId?: number
  onSelect: (id: number | undefined) => void
}

function containsId(node: CategoryNode, id: number | undefined): boolean {
  if (id === undefined) return false
  return node.id === id || node.children.some((c) => containsId(c, id))
}

export function CategoryTree({ nodes, selectedId, onSelect }: Props) {
  return (
    <ul className="category-tree">
      {nodes.map((node) => {
        const selected = node.id === selectedId
        const expanded = containsId(node, selectedId)
        return (
          <li key={node.id}>
            <button
              type="button"
              className={selected ? 'category-tree__item category-tree__item--active' : 'category-tree__item'}
              onClick={() => onSelect(selected ? undefined : node.id)}
            >
              <span>{node.name}</span>
              <span className="category-tree__count">{node.productCount}</span>
            </button>
            {expanded && node.children.length > 0 && (
              <CategoryTree nodes={node.children} selectedId={selectedId} onSelect={onSelect} />
            )}
          </li>
        )
      })}
    </ul>
  )
}
