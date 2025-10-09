import { Routes } from '@angular/router';
import { Login } from './login/login';
import { Home } from './home/home';
import { AuthGuard } from './auth-guard';




export const routes: Routes = [
    { path: '', redirectTo: 'login', pathMatch: 'full' }, // default redirect
    { path: 'login', component: Login },
    { path: 'home', component: Home, canActivate: [AuthGuard] }

];
