let subjectId = '';
let sectionId = '';
let sectionName = '';
let knownConsumerId = '';
let consumerId = '';
let customConsumerName = '';

describe('Пользователь заходит на страницу секций', () => {
  describe('Секции', () => {
    beforeEach(() => {
      cy.login().then(() => {
        cy.visit('/');
      });
      cy.createSubject().then((data) => {
        subjectId = data.id;
      });

      cy.subjects().then((data) => {
        cy.visit(`subject/${data[0].id}`);
        subjectId = data[0].id;

        cy.createSection(subjectId).then((data) => {
          sectionId = data.id;
          sectionName = data.name;
        });
      });
    });

    afterEach(() => {
      cy.deleteSection(sectionId);
      cy.removeSubject(subjectId);
    });

    it('Создает секцию и видит ее в списке секций', () => {
      cy.getByTestId('SectionElement').should('contain', sectionName);
    });

    it('Редактирует секцию и видит данные в списке секций', () => {
      cy.updateSection(sectionId).then((data) => {
        sectionName = data.name;
        cy.getByTestId('SectionElement').should('contain', sectionName);
      });
    });
  });

  describe('Потребители', () => {
    beforeEach(() => {
      cy.login().then(() => {
        cy.visit('/');
      });

      cy.createSubject().then((data) => {
        subjectId = data.id;
      });

      cy.subjects().then((data) => {
        cy.visit(`subject/${data[0].id}`);
        subjectId = data[0].id;

        cy.createSection(subjectId).then((data) => {
          sectionId = data.id;
          sectionName = data.name;
        });

        cy.getKnownConsumer(subjectId).then((data) => {
          knownConsumerId = data.items[0].id;

          cy.createConsumer(sectionId, knownConsumerId).then((data) => {
            consumerId = data.id;
            customConsumerName = data.customName!;
          });
        });
      });
    });

    afterEach(() => {
      cy.deleteConsumer(consumerId);
      cy.deleteSection(sectionId);
      cy.removeSubject(subjectId);
    });

    it('Создает потребителя и видит его в таблице, закрепленным под секцией', () => {
      cy.getByTestId('ConsumerElement').should('contain', customConsumerName);
    });

    it('Редактирует потребителя и видит данные в списке потребителей', () => {
      cy.updateConsumer(sectionId, knownConsumerId, consumerId).then((data) => {
        customConsumerName = data.customName!;
        cy.getByTestId('ConsumerElement').should('contain', customConsumerName);
      });
    });

    it('Создает кастомного потребителя и видит его в списке потребителей', () => {
      cy.createCustomConsumer(sectionId, subjectId);
      cy.getByTestId('ConsumerElement').should('contain', 'TEST CUSTOM CONSUMER NAME');
    });
  });
});
