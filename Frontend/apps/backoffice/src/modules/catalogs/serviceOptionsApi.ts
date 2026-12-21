import { http } from '@/api/http'
import type { PagedResponse } from '@/api/contracts'

export interface OptionValue {
    Id: number
    Code: string
    Name: string
    NameEn: string | null
    SortOrder: number
    IsDisabled: boolean
}

export interface Parameter extends OptionValue {
    IsRequired: boolean
    Values: OptionValue[]
}

export interface Definition {
    Revision: number
    Parameters: Parameter[]
}

interface Item {
    Name: string
    Revision: number
    ServiceTypeId: number
    IsDisabled: boolean
}

export interface Choice {
    ParameterId: number
    ValueId: number
}

export interface Coverage {
    Program: string
    Territory: string
    Risks: string[]
    InsuredAmount: number | null
    Deductible: number | null
    RateId: number | null
}

export interface Variant {
    Coverage?: Coverage | null
    Id: number
    IsDisabled: boolean
    Values: Choice[]
}

interface Result {
    Revision: number
    Variant: Variant
}

export function optionsApi(typeId: number, itemId: number) {
    const type = '/api/v1/services/service-types/' + typeId
    const item = '/api/v1/services/service-items/' + itemId
    const variants = item + '/variants'
    return {
        loadDefinition: () => http.get<Definition>(type + '/parameters'),
        loadClass: () => http.get<{ Id: number, Name: string }>(type),
        loadItem: () => http.get<Item>(item),
        save: (definition: Definition) => http.put<Definition>(type + '/parameters', definition),
        list: (page: number, disabled: string) => http.get<PagedResponse<Variant>>(variants, {
            params: { page, pageSize: 20, 'filter.isDisabled': disabled || undefined },
        }),
        resolve: (Revision: number, Values: Choice[]) =>
            http.post<Result>(variants, { Revision, Values, ServiceTypeId: typeId }),
        saveCoverage: (Revision: number, variantId: number, Coverage: Coverage) =>
            http.put<Result>(variants + '/' + variantId + '/insurance-coverage', { Revision, Coverage }),
        toggle: (Revision: number, variant: Variant) =>
            http.put<Result>(variants + '/' + variant.Id, { Revision, IsDisabled: !variant.IsDisabled, ServiceTypeId: typeId }),
    }
}
