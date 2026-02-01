export interface EngineerDto {
  id: number;
  email: string;
  fullName: string;
  countryCode: string;
  mobileNumber: string;
  city: string;
  country: string;
  workPreference: string;
  personalIntroVideoUrl?: string;
  createdAt: Date;
}

export interface CreateEngineerDto {
  email: string;
  fullName: string;
  countryCode: string;
  mobileNumber: string;
  city: string;
  country: string;
  workPreference: string;
  personalIntroVideoUrl?: string;
}
