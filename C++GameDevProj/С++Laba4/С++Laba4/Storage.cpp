#include "Storage.h"
#include"Resource.h"
#include"Grain.h"
#include"Milk.h"
#include"Egg.h"
#include<memory>
#include<span>

Storage::Storage() {
	ress.push_back(std::make_unique<Grain>());
	ress.push_back(std::make_unique<Milk>());
	ress.push_back(std::make_unique<Egg>());
};

std::span<std::unique_ptr<Resource>> Storage::GetRes() {
	return ress;
}