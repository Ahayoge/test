import { subjects } from './commands/subjects.ts';
import * as mainCommands from './commands/main.ts';
import * as commonCommands from './commands/common.ts';
import * as sectionCommands from './commands/section.ts';
import * as consumerCommands from './commands/consumer.ts';

Cypress.Commands.add('subjects', subjects);
Cypress.Commands.addAll(mainCommands);
Cypress.Commands.addAll(commonCommands);
Cypress.Commands.addAll(sectionCommands);
Cypress.Commands.addAll(consumerCommands);
Cypress.Commands.overwrite('intercept', () => {});

export {};
