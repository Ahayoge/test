import {
  ConsumerModel,
  CreateConsumerRequest,
  CreateCustomConsumerRequest,
  KnownConsumerModelPagedList,
  UpdateConsumerRequest
} from '@generatedapi';

export const defaultConsumer = (sectionId: string, knownConsumerId: string) => {
  return {
    sectionId: sectionId,
    knownConsumerId: knownConsumerId,
    customName: 'TEST CUSTOM NAME',
    quantity: 5,
    installedCapacityPerUnit: 3
  };
};

export const defaultUpdateConsumer = (
  sectionId: string,
  knownConsumerId: string,
  consumerId: string
) => {
  return {
    id: consumerId,
    sectionId: sectionId,
    knownConsumerId: knownConsumerId,
    customName: 'UPDATE CUSTOM NAME',
    quantity: 5,
    installedCapacityPerUnit: 3
  };
};

const defaultCustomConsumer = (sectionId: string, subjectId: string) => {
  return {
    consumerCategory: 'One',
    consumerGroup: 'Unknown',
    consumerType: 'Apartment',
    cosj: 0.85,
    installedCapacityPerUnit: 3,
    measureUnit: 'test',
    name: 'TEST CUSTOM CONSUMER NAME',
    quantity: 5,
    sectionId: sectionId,
    subjectId: subjectId
  };
};

export const createConsumer = (
  sectionId: string,
  knownConsumerId: string,
  dto: CreateConsumerRequest
) => {
  return cy
    .request({
      method: 'POST',
      url: `${Cypress.env('api_url')}/consumers`,
      headers: {
        Authorization: `Bearer ${localStorage.getItem('accessToken')}`
      },
      body: dto ?? defaultConsumer(sectionId, knownConsumerId)
    })
    .then(({ body }) => {
      return body;
    });
};

export const updateConsumer = (
  sectionId: string,
  knownConsumerId: string,
  consumerId: string,
  dto: UpdateConsumerRequest
) => {
  return cy
    .request({
      method: 'PUT',
      url: `${Cypress.env('api_url')}/consumers`,
      headers: {
        Authorization: `Bearer ${localStorage.getItem('accessToken')}`
      },
      body: dto ?? defaultUpdateConsumer(sectionId, knownConsumerId, consumerId)
    })
    .then(({ body }) => {
      return body;
    });
};

export const deleteConsumer = (consumerId: string) => {
  return cy.request({
    method: 'DELETE',
    url: `${Cypress.env('api_url')}/consumers/${consumerId}`,
    headers: {
      Authorization: `Bearer ${localStorage.getItem('accessToken')}`
    }
  });
};

export const getKnownConsumer = (
  subjectId: string,
  name: string = '',
  page: number = 1,
  pageSize: number = 10
) => {
  return cy
    .request({
      method: 'GET',
      url: `${Cypress.env('api_url')}/consumers/known?name=${name}&page=${page}&pageSize=${pageSize}&subjectId=${subjectId}`,
      headers: {
        Authorization: `Bearer ${localStorage.getItem('accessToken')}`
      }
    })
    .then((response) => response.body);
};

export const createCustomConsumer = (
  sectionId: string,
  subjectId: string,
  dto: CreateCustomConsumerRequest
) => {
  return cy.request({
    method: 'POST',
    url: `${Cypress.env('api_url')}/consumers/custom`,
    headers: {
      Authorization: `Bearer ${localStorage.getItem('accessToken')}`
    },
    body: dto ?? defaultCustomConsumer(sectionId, subjectId)
  });
};

export const findCustomConsumer = () => {
  cy.getByTestId('AddConsumerButton').click();
  cy.getByTestId('ConsumersTypeList').focus();
};

declare global {
  namespace Cypress {
    interface Chainable {
      createConsumer(
        sectionId: string,
        knownConsumerId: string,
        dto?: CreateConsumerRequest
      ): Chainable<ConsumerModel>;
      updateConsumer(
        sectionId: string,
        knownConsumerId: string,
        consumerId: string,
        dto?: UpdateConsumerRequest
      ): Chainable<ConsumerModel>;
      deleteConsumer(consumerId: string): Chainable;
      getKnownConsumer(
        subjectId: string,
        name?: string,
        page?: number,
        pageSize?: number
      ): Chainable<KnownConsumerModelPagedList>;
      createCustomConsumer(
        sectionId: string,
        subjectId: string,
        dto?: CreateCustomConsumerRequest
      ): Chainable;
      findCustomConsumer(): Chainable;
    }
  }
}
