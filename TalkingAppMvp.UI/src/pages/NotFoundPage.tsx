import { Link } from 'react-router-dom';

const NotFoundPage = () => {
  return (
    <div className="min-h-screen bg-gradient-to-b from-[#EAEFEF] via-white to-[#EAEFEF] flex items-center justify-center px-4">
      <div className="text-center space-y-6 max-w-md">
        <div className="text-8xl">😵</div>
        <h1 className="text-4xl font-bold text-[#25343F]">Sayfa Bulunamadı</h1>
        <p className="text-lg text-[#25343F]/70">
          Aradığınız sayfa mevcut değil veya taşınmış olabilir.
        </p>
        <div className="space-y-4">
          <Link
            to="/"
            className="inline-block px-6 py-3 bg-gradient-to-r from-[#FF9B51] to-[#ff8628] text-white font-semibold rounded-lg hover:shadow-lg hover:-translate-y-0.5 transition-all"
          >
            Ana Sayfa'ya Dön
          </Link>
          <div>
            <Link
              to="/auth"
              className="text-[#FF9B51] hover:text-[#ff8628] font-medium"
            >
              Giriş Yap →
            </Link>
          </div>
        </div>
      </div>
    </div>
  );
};

export default NotFoundPage;