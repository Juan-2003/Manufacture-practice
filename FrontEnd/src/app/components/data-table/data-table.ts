import { Component, EventEmitter, Input, Output } from '@angular/core';

@Component({
  selector: 'data-table',
  standalone: true,
  imports: [],
  templateUrl: './data-table.html',
  styleUrl: './data-table.scss',
})
export class DataTable {
    @Input() title : string = '';
    @Input() columns : any[] = [];
    @Input() data : any[] = [];

    @Output() add = new EventEmitter<void>();
    @Output() update = new EventEmitter<void>();
    @Output() delete = new EventEmitter<any>();

    public onAdd(){
        this.add.emit();
    }
    
    public onUpdate(item:any){
        this.update.emit(item)
    }
    
    public onDelete(item:any){
        this.delete.emit(item);
    }


}
