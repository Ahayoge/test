import { rules } from '@screens/Main'

export const schema = {
  name: {
    required: rules.required,
  },

  region: {
    required: rules.required,
  },

  totalArea: rules.required,
}
