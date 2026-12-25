import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { RegisterPage } from './register.page';

describe('RegisterPage validation', () => {
  it('requires valid email, 5-rule strong password, and matching confirmation', async () => {
    await TestBed.configureTestingModule({
      imports: [RegisterPage],
      providers: [provideRouter([]), provideHttpClient()],
    }).compileComponents();

    const fixture = TestBed.createComponent(RegisterPage);
    const cmp = fixture.componentInstance;

    cmp.email.set('invalid-email');
    cmp.password.set('weak');
    cmp.confirmPassword.set('weak');
    expect(cmp.canSubmit()).toBe(false);

    cmp.email.set('dev@selfgrid.local');
    cmp.password.set('Strong@123');
    cmp.confirmPassword.set('Different@123');
    expect(cmp.strengthScore()).toBe(5);
    expect(cmp.canSubmit()).toBe(false);

    cmp.confirmPassword.set('Strong@123');
    expect(cmp.canSubmit()).toBe(true);
  });
});
