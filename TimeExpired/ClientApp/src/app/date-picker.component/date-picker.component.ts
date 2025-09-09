import { Component } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { MatDatepickerInputEvent } from '@angular/material/datepicker';

@Component({
  selector: 'app-date-picker',
  templateUrl: './date-picker.component.html'
})
export class DatePickerComponent {
  private apiUrl = 'https://localhost:5001/api/date'; // adjust port to match your .NET API

  constructor(private http: HttpClient) { }

  onDateChange(event: MatDatepickerInputEvent<Date>) {
    if (event.value) {
      this.http.post(this.apiUrl, event.value).subscribe({
        next: (res: any) => alert('Success: ' + res.message),
        error: () => alert('Error calling API')
      });
    }
  }
}
