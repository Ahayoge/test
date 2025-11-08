import { IValidationFunctionResponse } from './validation.types'

const emailValidate = (email: string): IValidationFunctionResponse | null => {
  if (!email) {
    return { key: 'email', message: 'Введите email' }
  } else {
    if (!/^\w+([.-]?\w+)*@\w+([.-]?\w+)*(\.\w\w+)+$/.test(email)) {
      return { key: 'email', message: 'Email введен неправильно' }
    }
  }
  return null
}

const passwordValidate = (password: string): IValidationFunctionResponse | null => {
  if (!password) {
    return { key: 'password', message: 'Введите пароль' }
  }
  return null
}

const lastNameValidate = (lastName: string): IValidationFunctionResponse | null => {
  if (!lastName) {
    return { key: 'lastName', message: 'Введите Фамилию' }
  }
  return null
}

const firstNameValidate = (firstName: string): IValidationFunctionResponse | null => {
  if (!firstName) {
    return { key: 'firstName', message: 'Введите Имя' }
  }
  return null
}

const validateName = (name: string): IValidationFunctionResponse | null => {
  if (!name) {
    return { key: 'name', message: 'Введите Название' }
  }
  return null
}

const validateFloors = (floors: string): IValidationFunctionResponse | null => {
  if (!floors) {
    return { key: 'floors', message: 'Введите Количество' }
  }
  if (isNaN(Number(floors))) {
    return { key: 'floors', message: 'Введите числом' }
  }
  return null
}

const validatePowerLimit = (powerLimit: string): IValidationFunctionResponse | null => {
  if (!powerLimit) {
    return { key: 'powerLimit', message: 'Введите Мощность' }
  }
  if (isNaN(Number(powerLimit))) {
    return { key: 'powerLimit', message: 'Введите числом' }
  }
  return null
}

const validateSectionId = (sectionId: string): IValidationFunctionResponse | null => {
  if (!sectionId) {
    return { key: 'sectionId', message: 'Выберите секцию' }
  }
  return null
}

const validateQuantity = (quantity: string): IValidationFunctionResponse | null => {
  if (!quantity) {
    return { key: 'quantity', message: 'Введите Количество' }
  }
  return null
}

const validateInstalledCapacityPerUnit = (
  installedCapacityPerUnit: string
): IValidationFunctionResponse | null => {
  if (!installedCapacityPerUnit) {
    return { key: 'installedCapacityPerUnit', message: 'Введите Мощность' }
  }
  if (isNaN(Number(installedCapacityPerUnit))) {
    return { key: 'installedCapacityPerUnit', message: 'Введите числом' }
  }
  return null
}

const validateCustomName = (customName: string): IValidationFunctionResponse | null => {
  if (!customName) {
    return { key: 'customName', message: 'Введите Название' }
  }
  return null
}

const validateRegion = (
  region: string,
  regionsList: string[]
): IValidationFunctionResponse | null => {
  if (!region) {
    return { key: 'region', message: 'Введите регион' }
  }

  if (!regionsList.includes(region)) {
    return {
      key: 'region',
      message: 'Выберите значение из списка регионов',
    }
  }
  return null
}

const validateKnownConsumerTitle = (
  knownConsumerTitle: string,
  consumersList: string[]
): IValidationFunctionResponse | null => {
  if (!knownConsumerTitle) {
    return { key: 'knownConsumerTitle', message: 'Выберите потребителя' }
  }
  if (!consumersList.includes(knownConsumerTitle)) {
    return {
      key: 'knownConsumerTitle',
      message: 'Выберите значение из списка потребителей',
    }
  }
  return null
}

const validateCosj = (cosj: number): IValidationFunctionResponse | null => {
  if (!cosj) {
    return { key: 'cosj', message: 'Введите Cosj' }
  }

  if (cosj < 0 || cosj > 1) {
    return { key: 'cosj', message: 'Cosj должен быть в диапазоне от 0 до 1' }
  }

  return null
}

const validateMeasureUnit = (measureUnit: string): IValidationFunctionResponse | null => {
  if (!measureUnit) {
    return { key: 'measureUnit', message: 'Введите единицу измерения' }
  }
  return null
}

const validateConsumerType = (consumerType: string): IValidationFunctionResponse | null => {
  if (!consumerType) {
    return { key: 'consumerType', message: 'Выберите подтип потребителя' }
  }
  return null
}

const validateConsumerGroup = (consumerType: string): IValidationFunctionResponse | null => {
  if (!consumerType) {
    return { key: 'consumerGroup', message: 'Выберите группу потребителя' }
  }
  return null
}

const validateConsumerCategory = (consumerType: string): IValidationFunctionResponse | null => {
  if (!consumerType) {
    return { key: 'consumerGroup', message: 'Выберите категорию потребителя' }
  }
  return null
}

const validateNameUser = (name: string): IValidationFunctionResponse | null => {
  if (!name) {
    return { key: 'name', message: 'Введите имя' }
  }
  return null
}

const validateSurnameUser = (surname: string): IValidationFunctionResponse | null => {
  if (!surname) {
    return { key: 'surname', message: 'Введите фамилию' }
  }
  return null
}

export const validation = {
  emailValidate,
  passwordValidate,
  lastNameValidate,
  firstNameValidate,
  validateName,
  validateFloors,
  validateSectionId,
  validateKnownConsumerTitle,
  validatePowerLimit,
  validateQuantity,
  validateInstalledCapacityPerUnit,
  validateCustomName,
  validateRegion,
  validateCosj,
  validateMeasureUnit,
  validateConsumerType,
  validateConsumerGroup,
  validateConsumerCategory,
  validateSurnameUser,
  validateNameUser,
}
