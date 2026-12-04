export interface RawMaterial {
    id : number
    partNumber: string;
    description: string;
    onHandQty: number;
    unitOfMeasure: string;
    updated?: string;
    updatedBy?: string;
}