import { Routes } from '@angular/router';
import { EngineerFormComponent } from './components/engineer-form/engineer-form.component';
import { EngineerListComponent } from './components/engineer-list/engineer-list.component';
import { LoginComponent } from './components/login/login.component';

export const routes: Routes = [
  { path: '', component: EngineerFormComponent },
  { path: 'login', component: LoginComponent },
  { path: 'engineers', component: EngineerListComponent },
  { path: '**', redirectTo: '' },
];
