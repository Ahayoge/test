import { ChangeEvent, FC, ReactNode, useContext } from 'react'

import { Theme, ThemeContext, ThemeContextType } from '@utils'

const ThemeWrapper: FC<{ children: ReactNode }> = ({ children }) => {
  const { theme, changeTheme } = useContext(ThemeContext) as ThemeContextType
  const handleThemeChange = (event: ChangeEvent<HTMLSelectElement>) => {
    changeTheme(event.target.value as Theme)
  }

  return (
    <div data-theme={theme}>
      <select name="toggleTheme" onChange={handleThemeChange}>
        <option value="light">Light</option>
        <option value="dark">Dark</option>
      </select>
      {children}
    </div>
  )
}
export default ThemeWrapper
