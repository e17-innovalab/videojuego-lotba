import { AlertCircle, Clock, MessageSquareHeart, Sparkles } from 'lucide-react';
import { showcaseConfig } from '../../data/showcaseConfig';
import { ArcadeCard } from '../ui/ArcadeCard';
import { SectionHeading } from '../ui/SectionHeading';

const PURPOSE_PILLARS = [
  {
    icon: Sparkles,
    accent: 'pink' as const,
    tag: 'LA PROBLEMÁTICA',
    title: 'Mecanismos invisibles en entornos cotidianos',
    description:
      'Las plataformas de apuestas digitales y muchos consumos interactivos operan mediante recompensas variables, rachas, alertas de «casi ganar» e incentivos inmediatos a recuperar lo perdido, alcanzando cada vez más temprano a adolescentes.'
  },
  {
    icon: Clock,
    accent: 'yellow' as const,
    tag: 'LA METÁFORA JUGABLE (5–8 MIN)',
    title: 'Experimentar la inercia sin dinero ni casino',
    description:
      'En lugar de sermones teóricos o iconografía de apuestas reales, una partida breve en bicicleta permite sentir en primera persona cómo la velocidad entusiasma, comprime el margen de reacción y empuja a arriesgar de más.'
  },
  {
    icon: MessageSquareHeart,
    accent: 'green' as const,
    tag: 'EL PUENTE PEDAGÓGICO',
    title: 'De la partida individual a la palabra compartida',
    description:
      'Lo que pasa en la pista funciona como excusa segura para hablar en escuelas, clubes y talleres junto a Hablar es Ganar: reconocer presiones, poner límites propios y pedir ayuda a tiempo.'
  }
];

export function PurposeSection() {
  return (
    <section
      id="proposito"
      aria-labelledby="proposito-heading"
      className="relative border-b border-ivory/12 bg-[#16181d] py-16 sm:py-24"
    >
      <div className="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
        <div className="grid gap-10 lg:grid-cols-12 lg:items-end">
          <div className="lg:col-span-8">
            <SectionHeading
              eyebrow="Etapa 01 · Propósito y Problemática"
              routeMarker="Km 0.8 · Salida desde Reserva Ecológica"
              title="Un disparador lúdico para hablar de apuestas antes de perder el control"
              description="Frená a Tiempo nace para acompañar estrategias educativas y preventivas frente a la exposición adolescente a dinámicas de apuesta online, transformando conceptos abstractos en una vivencia concreta y conversable."
              accent="yellow"
            />
          </div>

          <div className="lg:col-span-4">
            <div className="flex items-center gap-4 rounded border border-ivory/15 bg-asphalt-card p-4">
              <img
                src="/assets/branding/hablar-es-ganar.png"
                alt="Identidad del programa Hablar es Ganar"
                className="h-12 w-auto shrink-0 rounded bg-ivory p-1.5 object-contain"
              />
              <div className="text-xs leading-snug">
                <p className="font-display text-sm font-extrabold tracking-wider uppercase text-chrono-yellow">
                  Articulado con {showcaseConfig.preventiveProgramName}
                </p>
                <p className="mt-0.5 text-ivory/75">
                  Desafío de innovación pública impulsado por LOTBA en innova.lab.
                </p>
              </div>
            </div>
          </div>
        </div>

        {/* Necessary ID anchor on heading wrapper for accessible aria-labelledby */}
        <span id="proposito-heading" className="sr-only">
          Propósito y problemática de Frená a Tiempo
        </span>

        <div className="mt-12 grid gap-6 md:grid-cols-3">
          {PURPOSE_PILLARS.map((pillar) => {
            const Icon = pillar.icon;
            return (
              <ArcadeCard key={pillar.title} accent={pillar.accent} as="article" className="flex flex-col p-6">
                <div className="mb-4 flex items-center justify-between">
                  <span className="font-display text-xs font-extrabold tracking-widest uppercase text-ivory/65">
                    {pillar.tag}
                  </span>
                  <span className="inline-flex h-10 w-10 items-center justify-center rounded border border-ivory/15 bg-asphalt-elevated text-chrono-yellow">
                    <Icon className="h-5 w-5" aria-hidden="true" />
                  </span>
                </div>
                <h3 className="font-display text-2xl font-extrabold tracking-wide uppercase text-ivory">
                  {pillar.title}
                </h3>
                <p className="mt-3 text-sm leading-relaxed text-ivory/80">{pillar.description}</p>
              </ArcadeCard>
            );
          })}
        </div>

        {/* Explicit Non-Clinical Ethical Boundary */}
        <div
          role="note"
          aria-label="Alcance ético y pedagógico"
          className="arcade-chamfer mt-10 border-2 border-brake-green/45 bg-brake-green/8 p-5 sm:p-6"
        >
          <div className="flex flex-col gap-4 sm:flex-row sm:items-start">
            <span className="inline-flex h-10 w-10 shrink-0 items-center justify-center rounded bg-brake-green/20 text-brake-green">
              <AlertCircle className="h-5 w-5" aria-hidden="true" />
            </span>
            <div className="space-y-1.5">
              <h3 className="font-display text-lg font-black tracking-wider uppercase text-brake-green">
                Alcance Ético: Disparador Pedagógico, No Evaluación Clínica
              </h3>
              <p className="text-sm leading-relaxed text-ivory/85">
                <strong>Frená a Tiempo no diagnostica, no clasifica personas ni realiza evaluaciones psicológicas o clínicas.</strong>{' '}
                Ninguna decisión tomada dentro de la partida etiqueta a quien juega: su único objetivo es
                habilitar preguntas reflexivas en un entorno cuidado y aportar indicadores grupales anónimos
                para fortalecer talleres educativos.
              </p>
            </div>
          </div>
        </div>
      </div>
    </section>
  );
}
