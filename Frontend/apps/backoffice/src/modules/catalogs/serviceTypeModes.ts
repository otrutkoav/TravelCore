const routeModes: Record<number, string> = {
    0: 'Вне маршрута',
    1: 'Автоматически',
    2: 'Вручную',
    3: 'Способ не задан',
}

export function routeModeLabel(value: unknown) {
    return routeModes[Number(value)] ?? 'Неизвестный режим'
}
