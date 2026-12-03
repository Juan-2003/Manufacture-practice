import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Customers } from './pages/customers/customers';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, Customers],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App {
  protected readonly title = signal('manufacture-practice-ui');
}
