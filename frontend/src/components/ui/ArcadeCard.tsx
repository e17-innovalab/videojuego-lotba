import type { ReactNode } from 'react';
import type { BrandAccent } from '../../types/showcase';

interface ArcadeCardProps {
  children: ReactNode;
  accent?: BrandAccent | 'neutral';
  className?: string;
  as?: 'div' | 'article' | 'section';
}

const ACCENT_STYLES: Record<BrandAccent | 'neutral', { border: string; bar: string }> = {
  yellow: {
    border: 'border-chrono-yellow/40 hover:border-chrono-yellow/80',
    bar: 'bg-chrono-yellow'
  },
  pink: {
    border: 'border-neon-pink/40 hover:border-neon-pink/80',
    bar: 'bg-neon-pink'
  },
  green: {
    border: 'border-brake-green/40 hover:border-brake-green/80',
    bar: 'bg-brake-green'
  },
  red: {
    border: 'border-overload-red/40 hover:border-overload-red/80',
    bar: 'bg-overload-red'
  },
  neutral: {
    border: 'border-ivory/15 hover:border-ivory/30',
    bar: 'bg-ivory/40'
  }
};

export function ArcadeCard({
  children,
  accent = 'neutral',
  className = '',
  as: Component = 'div'
}: ArcadeCardProps) {
  const styles = ACCENT_STYLES[accent];

  return (
    <Component
      className={`arcade-chamfer relative overflow-hidden border-2 bg-asphalt-card/95 transition-colors duration-200 ${styles.border} ${className}`}
    >
      <span
        aria-hidden="true"
        className={`pointer-events-none absolute inset-x-0 top-0 h-1 ${styles.bar}`}
      />
      {children}
    </Component>
  );
}
