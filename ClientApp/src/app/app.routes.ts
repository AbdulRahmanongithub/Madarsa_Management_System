import { Routes } from '@angular/router';
import { Login } from './login/login';


export const routes: Routes = [
    { path: '', redirectTo: 'login', pathMatch: 'full' }, // default redirect
    { path: 'login', component: Login }
];
