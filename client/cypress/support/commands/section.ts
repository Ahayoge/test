import { CreateSectionRequest, SectionModel, UpdateSectionRequest } from '@generatedapi';

const defaultSection = (subjectId: string) => {
  return {
    subjectId: subjectId,
    name: 'TEST SECTION NAME',
    powerLimit: 120,
    floors: 11,
    consumers: []
  };
};

export const defaultUpdateSection = (sectionId: string) => {
  return {
    id: sectionId,
    name: 'TEST UPDATE SECTION NAME',
    powerLimit: 120,
    floors: 11
  };
};

export const createSection = (subjectId: string, dto: CreateSectionRequest) => {
  return cy
    .request({
      method: 'POST',
      url: `${Cypress.env('api_url')}/sections`,
      headers: {
        Authorization: `Bearer ${localStorage.getItem('accessToken')}`
      },
      body: dto ?? defaultSection(subjectId)
    })
    .then((response) => {
      return response.body;
    });
};

export const updateSection = (sectionId: string, dto: UpdateSectionRequest) => {
  return cy
    .request({
      method: 'PUT',
      url: `${Cypress.env('api_url')}/sections/section`,
      headers: {
        Authorization: `Bearer ${localStorage.getItem('accessToken')}`
      },
      body: dto ?? defaultUpdateSection(sectionId)
    })
    .then(({ body }) => {
      return body;
    });
};

export const deleteSection = (sectionId: string) => {
  return cy.request({
    method: 'DELETE',
    url: `${Cypress.env('api_url')}/sections/${sectionId}`,
    headers: {
      Authorization: `Bearer ${localStorage.getItem('accessToken')}`
    }
  });
};

declare global {
  namespace Cypress {
    interface Chainable {
      createSection(subjectId: string, dto?: CreateSectionRequest): Chainable<SectionModel>;
      updateSection(sectionId: string, dto?: UpdateSectionRequest): Chainable<SectionModel>;
      deleteSection(sectionId: string): Chainable;
    }
  }
}
