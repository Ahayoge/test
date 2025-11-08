import { CreateSubjectRequest, SubjectModel, SubjectRequest } from '@generatedapi';
import { STORAGE_KEYS } from '../../../src/shared/const';

const defaultSubject = {
  name: 'TESTING NAME',
  description: 'description',
  region: 'Брянская область',
  correctionFactor: 0.81,
  totalArea: 100.5,
  customer: 'Alex'
};

const dafaultUpdateSubject = (subjectId: string) => {
  return {
    id: subjectId,
    name: 'UPDATE TESTING NAME',
    description: 'description',
    region: 'Брянская область',
    correctionFactor: 0.81,
    totalArea: 100.5,
    customer: 'Alex'
  };
};

export const createSubject = (dto: CreateSubjectRequest) => {
  return cy
    .request({
      method: 'POST',
      url: `${Cypress.env('api_url')}/subjects`,
      headers: {
        Authorization: `Bearer ${localStorage.getItem(STORAGE_KEYS.ACCESS_TOKEN)}`
      },
      body: dto ?? defaultSubject
    })
    .then((response) => response.body);
};

export const updateSubject = (subjectId: string, dto: SubjectRequest) => {
  return cy
    .request({
      method: 'PUT',
      url: `${Cypress.env('api_url')}/subjects`,
      headers: {
        Authorization: `Bearer ${localStorage.getItem(STORAGE_KEYS.ACCESS_TOKEN)}`
      },
      body: dto ?? dafaultUpdateSubject(subjectId)
    })
    .then((response) => response.body);
};

export const removeSubject = (subjectId: string) => {
  return cy.request({
    method: 'DELETE',
    url: `${Cypress.env('api_url')}/subjects/${subjectId}`,
    headers: {
      Authorization: `Bearer ${localStorage.getItem(STORAGE_KEYS.ACCESS_TOKEN)}`
    }
  });
};

declare global {
  namespace Cypress {
    interface Chainable {
      createSubject(dto?: CreateSubjectRequest): Chainable<SubjectModel>;
      updateSubject(subjectId?: string, dto?: SubjectRequest): Chainable<SubjectModel>;
      removeSubject(subjectId: string): Chainable;
    }
  }
}
