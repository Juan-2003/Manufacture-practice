export interface FormField {
    name: string;                       
    label: string;                     
    type: "text" | "number" | "select";
    required?: boolean;
    options?: { value: any; label: string }[];
}