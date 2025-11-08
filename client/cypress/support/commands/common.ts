import { selectByTestId } from '../../helpers/selectByTestId.ts';
import { AuthResponse } from '@generatedapi';
import { STORAGE_KEYS } from '../../../src/shared/const';

export const getByTestId = (testId: string) => {
  return cy.get(selectByTestId(testId));
};

export const login = (email: string = 'ilak8390@gmail.com', password: string = '12345') => {
  return cy
    .request({
      method: 'POST',
      url: `${Cypress.env('api_url')}/auth/login`,
      body: {
        email,
        password
      }
    })
    .then(({ body }): AuthResponse => {
      const token = body.accessToken;
      localStorage.setItem(STORAGE_KEYS.ACCESS_TOKEN, token);
      localStorage.setItem(STORAGE_KEYS.USER_DATA, JSON.stringify(body.user));

      return body;
    });
};

declare global {
  namespace Cypress {
    interface Chainable {
      getByTestId(testId: string): Chainable<JQuery<HTMLElement>>;
      login(email?: string, password?: string): Chainable<AuthResponse>;
    }
  }
}
