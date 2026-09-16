import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { LegalRagService } from '../../core/legal-rag.service';
import { MatterSummary, ReportDto, SearchHit } from '../../core/models';

type LoadState = 'idle' | 'loading' | 'ready' | 'error';

@Component({
  selector: 'app-workspace',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './workspace.component.html',
  styleUrl: './workspace.component.scss'
})
export class WorkspaceComponent implements OnInit {
  private readonly api = inject(LegalRagService);

  mattersState: LoadState = 'idle';
  searchState: LoadState = 'idle';
  reportState: LoadState = 'idle';

  matters: MatterSummary[] = [];
  selectedMatterId = '';
  mattersError = '';

  searchQuery = 'liquidated damages for payment default';
  searchHits: SearchHit[] = [];
  searchError = '';

  claimSummary =
    'Buyer failed to remit the purchase price after notice and the cure period expired. We seek liquidated damages under §7.3.';
  report: ReportDto | null = null;
  reportError = '';

  ngOnInit(): void {
    this.loadMatters();
  }

  loadMatters(): void {
    this.mattersState = 'loading';
    this.mattersError = '';
    this.api.listMatters().subscribe({
      next: (matters) => {
        this.matters = matters;
        this.mattersState = 'ready';
        if (matters.length && !this.selectedMatterId) {
          this.selectedMatterId = matters[0].matterId;
        }
      },
      error: (err) => {
        this.mattersState = 'error';
        this.mattersError = this.readError(err, 'Unable to load matters. Is the API running on :5088?');
      }
    });
  }

  selectMatter(matterId: string): void {
    this.selectedMatterId = matterId;
    this.searchHits = [];
    this.report = null;
    this.searchState = 'idle';
    this.reportState = 'idle';
  }

  runSearch(): void {
    if (!this.selectedMatterId || !this.searchQuery.trim()) {
      return;
    }

    this.searchState = 'loading';
    this.searchError = '';
    this.searchHits = [];

    this.api.search(this.selectedMatterId, this.searchQuery.trim()).subscribe({
      next: (response) => {
        this.searchHits = response.hits ?? [];
        this.searchState = 'ready';
      },
      error: (err) => {
        this.searchState = 'error';
        this.searchError = this.readError(err, 'Search failed.');
      }
    });
  }

  generateReport(): void {
    if (!this.selectedMatterId || !this.claimSummary.trim()) {
      return;
    }

    this.reportState = 'loading';
    this.reportError = '';
    this.report = null;

    this.api.generateReport(this.selectedMatterId, this.claimSummary.trim()).subscribe({
      next: (report) => {
        this.report = report;
        this.reportState = 'ready';
      },
      error: (err) => {
        this.reportState = 'error';
        this.reportError = this.readError(err, 'Report generation failed.');
      }
    });
  }

  scorePercent(score: number): string {
    const clamped = Math.min(1, Math.max(0, score));
    return `${Math.round(clamped * 100)}%`;
  }

  private readError(err: unknown, fallback: string): string {
    const anyErr = err as { error?: { detail?: string; title?: string }; message?: string };
    return anyErr?.error?.detail || anyErr?.error?.title || anyErr?.message || fallback;
  }
}
