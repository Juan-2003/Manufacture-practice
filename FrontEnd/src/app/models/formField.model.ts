export interface FormField {
    name: string;                       
    label: string;                     
    type: 'text' | 'number';
    required?: boolean;
    options?: { value: any; label: string }[];
}