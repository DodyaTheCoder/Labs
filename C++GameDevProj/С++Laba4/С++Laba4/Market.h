#pragma once
#include<unordered_map>
#include<typeindex>
#include<memory>
#include"Resource.h"

class Market
{
private:
	std::unordered_map<std::type_index, float> discs;
	std::unordered_map<std::type_index, int> selled;
public:
	bool SellRes(Resource& res, int count, float* gold);
	void CountDiscounts();
	std::unordered_map<std::type_index, float> GetDiscs();
};

