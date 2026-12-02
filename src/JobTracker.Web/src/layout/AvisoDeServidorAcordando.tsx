import { LoaderCircle } from 'lucide-react'
import { useServidorAcordando } from '@/api/servidorAcordando'

/** Aviso flutuante enquanto alguma requisição demora: o servidor ou o banco estão acordando. */
export function AvisoDeServidorAcordando() {
  const acordando = useServidorAcordando()

  return (
    <div role="status" aria-live="polite" className="pointer-events-none fixed inset-x-0 top-3 z-50 flex justify-center px-4">
      {acordando && (
        <p className="flex items-center gap-2 rounded-full border bg-background px-4 py-2 text-sm shadow-md">
          <LoaderCircle className="size-4 animate-spin" aria-hidden="true" />
          Acordando o servidor… isso pode levar até um minuto.
        </p>
      )}
    </div>
  )
}
