import { CommonModule } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { EngineerDto } from '../../models/engineer.model';
import { EngineerService, PaginatedResult } from '../../services/engineer.service';

@Component({
  selector: 'app-engineer-list',
  imports: [CommonModule],
  templateUrl: './engineer-list.component.html',
  styles: [],
})
export class EngineerListComponent implements OnInit {
  private engineerService = inject(EngineerService);
  private router = inject(Router);

  engineers = signal<EngineerDto[]>([]);
  isLoading = signal(false);
  errorMessage = signal<string | null>(null);
  currentPage = signal(1);
  pageSize = signal(10);
  totalPages = signal(0);
  totalCount = signal(0);

  Math = Math;

  ngOnInit(): void {
    this.loadEngineers();
  }

  loadEngineers(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    this.engineerService.getEngineers(this.currentPage(), this.pageSize()).subscribe({
      next: (result: PaginatedResult<EngineerDto>) => {
        this.engineers.set(result.items);
        this.totalPages.set(result.metadata.totalPages);
        this.totalCount.set(result.metadata.totalCount);
        this.isLoading.set(false);
      },
      error: (error) => {
        this.errorMessage.set('Failed to load engineers');
        this.isLoading.set(false);
      },
    });
  }

  goToPage(page: number): void {
    if (page >= 1 && page <= this.totalPages()) {
      this.currentPage.set(page);
      this.loadEngineers();
    }
  }

  previousPage(): void {
    if (this.currentPage() > 1) {
      this.currentPage.set(this.currentPage() - 1);
      this.loadEngineers();
    }
  }

  nextPage(): void {
    if (this.currentPage() < this.totalPages()) {
      this.currentPage.set(this.currentPage() + 1);
      this.loadEngineers();
    }
  }

  deleteEngineer(id: number): void {
    if (confirm('Are you sure you want to delete this engineer?')) {
      this.engineerService.deleteEngineer(id).subscribe({
        next: () => {
          this.loadEngineers();
        },
        error: (error) => {
          this.errorMessage.set('Failed to delete engineer');
        },
      });
    }
  }

  getPageNumbers(): number[] {
    const pages: number[] = [];
    const total = this.totalPages();
    const current = this.currentPage();

    if (total <= 7) {
      for (let i = 1; i <= total; i++) {
        pages.push(i);
      }
    } else {
      if (current <= 4) {
        for (let i = 1; i <= 5; i++) {
          pages.push(i);
        }
        pages.push(-1);
        pages.push(total);
      } else if (current >= total - 3) {
        pages.push(1);
        pages.push(-1);
        for (let i = total - 4; i <= total; i++) {
          pages.push(i);
        }
      } else {
        pages.push(1);
        pages.push(-1);
        for (let i = current - 1; i <= current + 1; i++) {
          pages.push(i);
        }
        pages.push(-1);
        pages.push(total);
      }
    }

    return pages;
  }
}
