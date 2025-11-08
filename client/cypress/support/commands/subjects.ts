import { SubjectModel } from '@generatedapi';

export const subjects = () => {
  return cy
    .request({
      method: 'GET',
      url: `${Cypress.env('api_url')}/subjects`,
      headers: {
        Authorization: `Bearer ${localStorage.getItem('accessToken')}`
      }
    })
    .then(({ body }) => {
      return body;
    });
};

declare global {
  namespace Cypress {
    interface Chainable {
      subjects(): Chainable<SubjectModel[]>;
    }
  }
}
