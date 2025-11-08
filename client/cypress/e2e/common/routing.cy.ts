let routingSubjectId = '';

describe('Роутинг', () => {
  describe('Пользователь не авторизован', () => {
    it('Переход на главную страницу', () => {
      cy.visit('/');
      cy.getByTestId('AuthPage').should('exist');
    });

    it('Переход открывает страницу профиля', () => {
      cy.visit('/account');
      cy.getByTestId('AuthPage').should('exist');
    });

    it('Переход открывает несуществующий маршрут', () => {
      cy.visit('/ksdjh');
      cy.getByTestId('AuthPage').should('exist');
    });
  });

  describe('Пользователь авторизован', () => {
    beforeEach(() => {
      cy.login().then(() => {
        cy.visit('/');
      });
      cy.createSubject().then((data) => {
        routingSubjectId = data.id;
      });
    });

    afterEach(() => {
      cy.removeSubject(routingSubjectId);
    });

    it('Переход открывает страницу с объектами', () => {
      cy.getByTestId('MainPage').should('exist');
    });

    it('Переход открывает страницу с секциями', () => {
      cy.subjects().then((data) => {
        cy.visit(`subject/${data[0].id}`);
      });
      cy.getByTestId('SubjectPage').should('exist');
    });

    it('Переход открывает страницу с аккаунтом', () => {
      cy.visit('/account');
      cy.getByTestId('AccountPage').should('exist');
    });

    it.skip('Переход открывает страницу с веб-отчетом', () => {});
  });
});
