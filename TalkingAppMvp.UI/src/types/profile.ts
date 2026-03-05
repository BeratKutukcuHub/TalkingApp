export interface Profile {
  id: string;
  userId: string;
  bio?: string;
  avatarUrl?: string;
  phoneNumber?: string;
}

export interface CreateProfileRequest {
  userId: string;
  bio?: string;
  avatarUrl?: string;
  phoneNumber?: string;
}

export interface UpdateProfileRequest {
  userId: string;
  bio?: string;
  avatarUrl?: string;
  phoneNumber?: string;
}
