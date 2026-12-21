export const partnerRoles = [
    { code: 'Supplier', label: 'Поставщик' },
    { code: 'Agent', label: 'Агент' },
]

export function roleNames(value: unknown) {
    if (!Array.isArray(value) || !value.length) return 'Без ролей'
    return value.map(code => partnerRoles.find(role => role.code === code)?.label ?? code).join(', ')
}
