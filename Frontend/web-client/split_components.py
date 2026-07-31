import os
import re

base_path = r'C:\Users\flori\Documents\Nagarro Internship\Nagarro-Project\Frontend\web-client\src\app\domain'
components = [
    {'file': r'progress\progress.ts', 'prefix': 'progress', 'rename': r'progress\progress.component.ts'},
    {'file': r'progress\user-goals\user-goals-panel.component.ts', 'prefix': 'user-goals-panel', 'rename': None},
    {'file': r'progress\user-goals\goal-stats.component.ts', 'prefix': 'goal-stats', 'rename': None},
    {'file': r'progress\user-goals\create-goal-modal.component.ts', 'prefix': 'create-goal-modal', 'rename': None},
    {'file': r'progress\user-goals\achieve-goal-modal.component.ts', 'prefix': 'achieve-goal-modal', 'rename': None}
]

for comp in components:
    full_path = os.path.join(base_path, comp['file'])
    if not os.path.exists(full_path):
        print(f"Skipping {full_path}")
        continue

    with open(full_path, 'r', encoding='utf-8') as f:
        content = f.read()

    # Regex for template and styles
    pattern = re.compile(r'template:\s*`([^`]*)`,\s*styles:\s*\[`([^`]*)`\]', re.DOTALL)
    match = pattern.search(content)

    if match:
        template = match.group(1).strip()
        css = match.group(2).strip()

        # Apply theme variables to css
        css = css.replace('#38bdf8', 'var(--green)')
        css = css.replace('#818cf8', 'var(--green)')
        css = css.replace('#3b82f6', 'var(--green)')
        css = css.replace('#6366f1', 'var(--green)')
        css = css.replace('#10b981', 'var(--green)')
        css = css.replace('#059669', 'var(--green)')
        css = css.replace('#22c55e', 'var(--green)')
        css = re.sub(r'rgba\(30,\s*41,\s*59,\s*[^)]+\)', 'var(--card-bg)', css)
        css = re.sub(r'rgba\(15,\s*23,\s*42,\s*[^)]+\)', 'var(--input-bg)', css)

        dir_path = os.path.dirname(full_path)
        
        # Write HTML
        html_path = os.path.join(dir_path, comp['prefix'] + '.component.html')
        with open(html_path, 'w', encoding='utf-8') as f:
            f.write(template)

        # Write CSS
        css_path = os.path.join(dir_path, comp['prefix'] + '.component.css')
        with open(css_path, 'w', encoding='utf-8') as f:
            f.write(css)

        # Replace in TS
        replacement = f"templateUrl: './{comp['prefix']}.component.html',\n  styleUrls: ['./{comp['prefix']}.component.css']"
        new_content = content[:match.start()] + replacement + content[match.end():]

        target_path = full_path
        if comp['rename']:
            target_path = os.path.join(base_path, comp['rename'])
            os.remove(full_path)

        with open(target_path, 'w', encoding='utf-8') as f:
            f.write(new_content)

        # Create Spec file
        spec_path = os.path.join(dir_path, comp['prefix'] + '.component.spec.ts')
        if not os.path.exists(spec_path):
            class_match = re.search(r'export class (\w+)', new_content)
            class_name = class_match.group(1) if class_match else 'UnknownComponent'
            ts_filename = os.path.basename(target_path).replace('.ts', '')
            spec_content = f"""import {{ ComponentFixture, TestBed }} from '@angular/core/testing';
import {{ {class_name} }} from './{ts_filename}';
import {{ HttpClientTestingModule }} from '@angular/common/http/testing';

describe('{class_name}', () => {{
  let component: {class_name};
  let fixture: ComponentFixture<{class_name}>;

  beforeEach(async () => {{
    await TestBed.configureTestingModule({{
      imports: [{class_name}, HttpClientTestingModule]
    }})
    .compileComponents();
    
    fixture = TestBed.createComponent({class_name});
    component = fixture.componentInstance;
    fixture.detectChanges();
  }});

  it('should create', () => {{
    expect(component).toBeTruthy();
  }});
}});
"""
            with open(spec_path, 'w', encoding='utf-8') as f:
                f.write(spec_content)
