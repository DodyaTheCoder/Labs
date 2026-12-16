#pragma once
#include<vector>
#include<span>
#include<memory>
#include"Resource.h"


class Storage
{
private:
	std::vector<std::unique_ptr<Resource>> ress;
public:
	Storage();

	std::span<std::unique_ptr<Resource>> GetRes();
};

