const fs = require('fs');
const path = require('path');

const components = [
    { file: 'progress/progress.ts', prefix: 'progress' },
    { file: 'progress/user-goals/user-goals-panel.component.ts', prefix: 'user-goals-panel' },
    { file: 'progress/user-goals/goal-stats.component.ts', prefix: 'goal-stats' },
    { file: 'progress/user-goals/create-goal-modal.component.ts', prefix: 'create-goal-modal' },
    { file: 'progress/user-goals/achieve-goal-modal.component.ts', prefix: 'achieve-goal-modal' }
];

const basePath = path.join(__dirname, 'src/app/domain');

components.forEach(comp => {
    const fullPath = path.join(basePath, comp.file);
    if (!fs.existsSync(fullPath)) return;
    
    let content = fs.readFileSync(fullPath, 'utf8');
    
    // Extract template
    const templateMatch = content.match(/template:\s*\([\s\S]*?)\,?\s*styles:/);
    if (!templateMatch) {
      const templateOnlyMatch = content.match(/template:\s*\([\s\S]*?)\\s*}\)/);
      if(templateOnlyMatch) {
         fs.writeFileSync(path.join(path.dirname(fullPath), comp.prefix + '.component.html'), templateOnlyMatch[1].trim());
         content = content.replace(/template:\s*\[\s\S]*?\/, \	emplateUrl: './\.component.html'\);
      }
    } else {
      fs.writeFileSync(path.join(path.dirname(fullPath), comp.prefix + '.component.html'), templateMatch[1].trim());
      
      // Extract styles
      const stylesMatch = content.match(/styles:\s*\[\([\s\S]*?)\\]/);
      if (stylesMatch) {
          let css = stylesMatch[1].trim();
          
          // Replace colors with theme variables
          css = css.replace(/#38bdf8/g, 'var(--green)')
                   .replace(/#818cf8/g, 'var(--green)')
                   .replace(/rgba\(30, 41, 59, [^\)]+\)/g, 'var(--card-bg)')
                   .replace(/rgba\(15, 23, 42, [^\)]+\)/g, 'var(--input-bg)')
                   .replace(/#3b82f6/g, 'var(--green)')
                   .replace(/#6366f1/g, 'var(--green)')
                   .replace(/#10b981/g, 'var(--green)')
                   .replace(/#059669/g, 'var(--green)')
                   .replace(/#22c55e/g, 'var(--green)');

          fs.writeFileSync(path.join(path.dirname(fullPath), comp.prefix + '.component.css'), css);
          
          // Replace in ts file
          content = content.replace(/template:\s*\[\s\S]*?\,?\s*styles:\s*\[\[\s\S]*?\\]/, \	emplateUrl: './\.component.html',\\n  styleUrls: ['./\.component.css']\);
      }
    }

    // Rename progress.ts to progress.component.ts if needed
    let newFullPath = fullPath;
    if(comp.file === 'progress/progress.ts') {
       newFullPath = path.join(path.dirname(fullPath), 'progress.component.ts');
       fs.unlinkSync(fullPath);
       // Also fix the export class Progress to ProgressComponent? 
       // We'll leave it as Progress or ProgressComponent depending on routes
    }
    fs.writeFileSync(newFullPath, content);
    
    // Create spec file
    const specPath = path.join(path.dirname(newFullPath), comp.prefix + '.component.spec.ts');
    if (!fs.existsSync(specPath)) {
        const classNameMatch = content.match(/export class (\w+)/);
        const className = classNameMatch ? classNameMatch[1] : 'UnknownComponent';
        const specContent = \import { ComponentFixture, TestBed } from '@angular/core/testing';
import { \ } from './\';
import { HttpClientTestingModule } from '@angular/common/http/testing';

describe('\', () => {
  let component: \;
  let fixture: ComponentFixture<\>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [\, HttpClientTestingModule]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(\);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
\;
        fs.writeFileSync(specPath, specContent);
    }
});
