import { PageHeader } from '../components/layout/PageHeader';
import { PurposeSection } from '../components/sections/PurposeSection';
import { ReflectionSection } from '../components/sections/ReflectionSection';

export default function PurposePage() {
  return (
    <>
      <PageHeader
        eyebrow="Propósito Educativo y Cierre Reflexivo"
        routeMarker="Km 4.2 · Enfoque Pedagógico No Clínico"
        title="Una experiencia jugable para habilitar la conversación a tiempo"
        description="Comprendé por qué una metáfora urbana sin dinero ni casino abre diálogo honesto con adolescentes junto a Hablar es Ganar, culminando en la pausa reflexiva."
        accent="yellow"
      />
      <PurposeSection />
      <ReflectionSection />
    </>
  );
}
