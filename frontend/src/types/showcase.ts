export type BrandAccent = 'yellow' | 'pink' | 'green' | 'red';

export interface GameplayCapture {
  id: string;
  title: string;
  zone: string;
  caption: string;
  alt: string;
  imageUrl: string;
  width: number;
  height: number;
}

export interface GameplayCover {
  imageUrl: string;
  alt: string;
  caption: string;
  width: number;
  height: number;
}

export interface ShowcaseConfig {
  gameTitle: string;
  teamName: string;
  programName: string;
  programEdition: string;
  challengeSponsor: string;
  preventiveProgramName: string;
  repositoryUrl: string;
  /** Optional embeddable YouTube/Vimeo or MP4 URL. Null renders the honest in-production HUD stage. */
  trailerEmbedUrl: string | null;
  /** Optional direct video file URL (.mp4 / .webm) if hosted statically. */
  trailerDirectVideoUrl: string | null;
  /** Promotional 16-bit cover art (distinct from real gameplay captures). */
  gameplayCover: GameplayCover;
  /** Real gameplay screenshots only. */
  gameplayCaptures: GameplayCapture[];
  /** Official public DEMO dashboard URL (100% synthetic/fictitious dataset). */
  analyticsDemoExternalUrl: string;
  /** Official Looker Studio embed URL for Analytics DEMO. */
  analyticsDemoEmbedUrl: string;
  /** Optional LOTBA institutional logo path once supplied by the team. */
  lotbaLogoUrl: string | null;
  /** Subject to team availability & authorization; disabled by default. */
  distribution: {
    apkDownloadUrl: string | null;
    webglPlayUrl: string | null;
  };
}

export interface RouteStop {
  id: string;
  kmLabel: string;
  zone: string;
  tempo: string;
  accent: BrandAccent;
  description: string;
}

export interface GameMechanic {
  id: string;
  tag: string;
  title: string;
  hudIcon: string;
  hudIconAlt: string;
  accent: BrandAccent;
  inTrackSummary: string;
  bettingMirror: string;
  conversationTrigger: string;
  telemetrySignal: string;
}

export interface GameEndingOutcome {
  id: 'brake' | 'route_complete' | 'overload';
  title: string;
  badge: string;
  hudIcon: string;
  accent: BrandAccent;
  inGameQuote: string;
  pedagogicalMeaning: string;
}

export interface DataPipelineStage {
  step: string;
  title: string;
  subtitle: string;
  accent: BrandAccent;
  summary: string;
  technicalGuarantee: string;
}

export interface ProjectDiscipline {
  id: string;
  name: string;
  accent: BrandAccent;
  contribution: string;
  deliverables: string[];
}

export interface TeamMemberLink {
  label: 'LinkedIn' | 'GitHub' | 'Portfolio' | 'Behance';
  url: string;
}

export interface TeamMember {
  id: string;
  name: string;
  role: string;
  discipline: string;
  /** Optional authorized photo path (e.g. '/assets/team/nombre.jpg'). Null renders clean monogram avatar. */
  photoUrl: string | null;
  bio: string;
  links: TeamMemberLink[];
  isPlaceholder?: boolean;
}
