import { authGuard, permissionGuard } from '@abp/ng.core';
import { Routes } from '@angular/router';
export const APP_ROUTES: Routes = [
  {
    path: '',
    pathMatch: 'full',
    loadComponent: () => import('./home/home.component').then(c => c.HomeComponent),
  },
  {
    path: 'projects',
    canActivate: [authGuard, permissionGuard],
    data: { requiredPolicy: 'ERPManagement.Projects' },
    loadComponent: () => import('./projects/project-list.component').then(c => c.ProjectListComponent),
  },
  {
    path: 'projects/new',
    canActivate: [authGuard, permissionGuard],
    data: { requiredPolicy: 'ERPManagement.Projects.Create' },
    loadComponent: () => import('./projects/project-form.component').then(c => c.ProjectFormComponent),
  },
  {
    path: 'projects/:id/edit',
    canActivate: [authGuard, permissionGuard],
    data: { requiredPolicy: 'ERPManagement.Projects.Edit' },
    loadComponent: () => import('./projects/project-form.component').then(c => c.ProjectFormComponent),
  },
  {
    path: 'activities',
    canActivate: [authGuard, permissionGuard],
    data: { requiredPolicy: 'ERPManagement.Activities' },
    loadComponent: () => import('./activities/activity-list.component').then(c => c.ActivityListComponent),
  },
  {
    path: 'account',
    loadChildren: () => import('@abp/ng.account').then(c => c.createRoutes()),
  },
  {
    path: 'identity',
    loadChildren: () => import('@abp/ng.identity').then(c => c.createRoutes()),
  },
  {
    path: 'tenant-management',
    loadChildren: () => import('@abp/ng.tenant-management').then(c => c.createRoutes()),
  },
  {
    path: 'setting-management',
    loadChildren: () => import('@abp/ng.setting-management').then(c => c.createRoutes()),
  },
];
