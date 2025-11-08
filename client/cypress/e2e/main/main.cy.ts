let mainSubjectId = '';
let mainSubjectName = '';

describe('Пользователь заходит на страницу объектов', () => {
  beforeEach(() => {
    cy.login();
    cy.createSubject().then((subject) => {
      mainSubjectId = subject.id;
      mainSubjectName = subject.name;
      cy.visit('/');
    });
  });

  afterEach(() => {
    cy.removeSubject(mainSubjectId);
  });

  it('Создает объект и видит его в списке объектов', () => {
    cy.getByTestId('SubjectElement').should('contain', mainSubjectName);
  });

  it('Редактирует объект и видит данные в объекте', () => {
    cy.updateSubject(mainSubjectId).then((newSubject) => {
      mainSubjectName = newSubject.name;
      cy.getByTestId('SubjectElement').should('contain', mainSubjectName);
    });
  });
});
