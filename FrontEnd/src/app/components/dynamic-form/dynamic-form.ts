import { Component, EventEmitter, Input, OnChanges, OnInit, Output } from "@angular/core";
import { FormField } from "../../models/formField.model";
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from "@angular/forms";

@Component({
  selector: 'dynamic-form',
  imports: [ReactiveFormsModule],
  templateUrl: './dynamic-form.html',
  styleUrl: './dynamic-form.scss',
})

export class DynamicForm implements OnInit, OnChanges{
    @Input() fields : FormField[] = []
    @Input() initialValue : any = null;
    @Output() save = new EventEmitter<any>();
    form = new FormGroup({});

    ngOnInit(): void{
        for(const field of this.fields){
            const validators = field.required ? [Validators.required] : [];
            this.form.addControl(field.name, new FormControl('', validators))
        }

        if(this.initialValue){
            this.form.patchValue(this.initialValue);
        }
    }

    ngOnChanges(): void{
        if(this.initialValue){
            this.form.patchValue(this.initialValue);
        }
    }

    public onSubmit() : void{
        if(this.form.invalid){
            this.form.markAllAsTouched();
            return;
        }
        this.save.emit(this.form.value)
    }

    public reset(): void{
        this.form.reset();
    }
}