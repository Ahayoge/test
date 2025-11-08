export const distributionToLeafAndGroup = <State extends Record<string, any>>(
  data: State[],
  parentIdKey: string,
  childrenKey: string
) => {
  type LeafType = State & { parentId: string }

  const groups: State[] = []
  const leafs: LeafType[] = []

  data.forEach((item) => {
    const groupItem = { ...item }
    delete groupItem[childrenKey]
    groups.push(groupItem)
  })

  data.forEach((item) => {
    if (item[childrenKey].length !== 0) {
      item[childrenKey].forEach((child: any) => {
        leafs.push({ ...child, parentId: item[parentIdKey] })
      })
    }
  })

  return { groups, leafs }
}
