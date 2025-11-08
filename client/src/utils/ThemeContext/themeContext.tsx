import { createContext, ReactNode, useState } from 'react'
import { Theme, ThemeContextType } from './theme.types.ts'

export const ThemeContext = createContext<ThemeContextType | null>(null)

interface IProps {
  children: ReactNode
}

export const ThemeProvider = (props: IProps) => {
  const [themeMode, setThemeMode] = useState<Theme>('light')
  return (
    <ThemeContext.Provider value={{ theme: themeMode, changeTheme: setThemeMode }}>
      {props.children}
    </ThemeContext.Provider>
  )
}
