import { Routes } from '@angular/router';
import { PrescricaoListComponent } from './application/prescricao-list.component';
import { PrescricaoFormComponent } from './application/prescricao-form.component';

export const routes: Routes = [
	{ path: '', component: PrescricaoListComponent },
	{ path: 'prescricoes', component: PrescricaoListComponent },
	{ path: 'prescricoes/nova', component: PrescricaoFormComponent },
	{ path: 'prescricoes/:id/editar', component: PrescricaoFormComponent },
];
