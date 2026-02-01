import { Routes } from '@angular/router';
import { EngineerFormComponent } from './components/engineer-form/engineer-form.component';
import { LoginComponent } from './components/login/login.component';

export const routes: Routes = [
  { path: '', component: EngineerFormComponent },
  { path: 'login', component: LoginComponent },
  { path: '**', redirectTo: '' },
];
