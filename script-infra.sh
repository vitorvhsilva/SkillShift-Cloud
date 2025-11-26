senha_db=SenhaForte123

az group create --name skillshift-rg --location brazilsouth
 
az appservice plan create --name skillshift-plan --resource-group skillshift-rg --sku B1
 
az webapp create --resource-group skillshift-rg --plan skillshift-plan --name skillshift-api --runtime "dotnet:8" --deployment-local-git
  
az sql server create --name skillshiftsqlserver --resource-group skillshift-rg --location brazilsouth --admin-user sqladmin --admin-password "$senha_db"
 
az sql db create --resource-group skillshift-rg --server skillshiftsqlserver --name SkillShiftDB --service-objective S0 --backup-storage-redundancy Local
 
az sql server firewall-rule create --resource-group skillshift-rg --server skillshiftsqlserver --name AllowAllIPs --start-ip-address 0.0.0.0 --end-ip-address 255.255.255.255