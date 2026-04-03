import { Component } from '@angular/core';
import { Activity, Flame, TrendingUp, Target } from 'lucide-angular';

interface Stat {
  title: string;
  value: string;
  change: string;
  icon: any;
  color: string;
}

interface Workout {
  name: string;
  duration: string;
  date: string;
}

interface DayProgress {
  day: string;
  progress: number;
}

@Component({
  selector: 'app-dashboard',
  standalone: false,
  templateUrl: './member-dashboard.component.html',
  styleUrls: ['./member-dashboard.component.css'], 
})
export class DashboardComponent {
  readonly Activity = Activity;
  readonly Flame = Flame;
  readonly TrendingUp = TrendingUp;
  readonly Target = Target;

  stats: Stat[] = [
    { title: 'Workouts This Week', value: '12', change: '+15%', icon: Activity, color: 'blue' },
    { title: 'Calories Burned', value: '3,240', change: '+8%', icon: Flame, color: 'orange' },
    { title: 'Active Minutes', value: '420', change: '+22%', icon: TrendingUp, color: 'green' },
    { title: 'Goals Achieved', value: '8/10', change: '80%', icon: Target, color: 'purple' },
  ];

  recentWorkouts: Workout[] = [
    { name: 'Morning Run', duration: '30 mins', date: '2024-06-10' },
    { name: 'Yoga Session', duration: '45 mins', date: '2024-06-09' },
    { name: 'Cycling', duration: '60 mins', date: '2024-06-08' },
    { name: 'HIIT Workout', duration: '20 mins', date: '2024-06-07' },
  ];

  weeklyProgress: DayProgress[] = [
    { day: 'Mon', progress: 60 },
    { day: 'Tue', progress: 80 },
    { day: 'Wed', progress: 50 },
    { day: 'Thu', progress: 70 },
    { day: 'Fri', progress: 90 },
    { day: 'Sat', progress: 40 },
    { day: 'Sun', progress: 100 },
  ];
}
