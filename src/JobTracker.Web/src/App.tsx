import { Route, Routes } from 'react-router'
import { PaginaInicial } from '@/paginas/PaginaInicial'
import { PaginaNaoEncontrada } from '@/paginas/PaginaNaoEncontrada'

export function App() {
  return (
    <Routes>
      <Route index element={<PaginaInicial />} />
      <Route path="*" element={<PaginaNaoEncontrada />} />
    </Routes>
  )
}
