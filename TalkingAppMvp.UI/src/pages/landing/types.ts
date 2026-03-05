import type { ComponentType } from 'react';

export type Feature = {
  icon: ComponentType<any>;
  title: string;
  description: string;
};

export type Plan = {
  name: string;
  price: string;
  period: string;
  features: string[];
  popular?: boolean;
};

export type Testimonial = {
  name: string;
  role: string;
  text: string;
  avatar: string;
};
