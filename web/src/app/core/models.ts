export interface MatterSummary {
  matterId: string;
  sectionCount: number;
  displayName: string;
}

export interface SearchHit {
  sectionId: string;
  title: string;
  excerpt: string;
  sourceDocument: string;
  ordinal: number;
  score: number;
}

export interface SearchResponse {
  matterId: string;
  query: string;
  hits: SearchHit[];
}

export interface CitationDto {
  sectionId: string;
  sectionTitle: string;
  quote: string;
  relevanceScore: number;
  sourceDocument: string;
  marker: string;
}

export interface ReportDto {
  reportId: string;
  matterId: string;
  title: string;
  body: string;
  citations: CitationDto[];
  generatedAtUtc: string;
}
