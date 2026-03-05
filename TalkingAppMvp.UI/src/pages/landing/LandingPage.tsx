import React from 'react';
import Header from './components/Header';
import HeroSection from './components/HeroSection';
import FeaturesSection from './components/FeaturesSection';
import PricingSection from './components/PricingSection';
import TestimonialsSection from './components/TestimonialsSection';
import Footer from './components/Footer';

import { features, plans, testimonials } from './data';

const LandingPage: React.FC = () => {
  return (
    <div className="min-h-screen overflow-x-hidden bg-gradient-to-b from-[#EAEFEF] via-white to-[#EAEFEF] text-[#25343F]">
      <Header />
      <HeroSection />
      <FeaturesSection features={features} />
      <PricingSection plans={plans} />
      <TestimonialsSection testimonials={testimonials} />
      <Footer />
    </div>
  );
};

export default LandingPage;
