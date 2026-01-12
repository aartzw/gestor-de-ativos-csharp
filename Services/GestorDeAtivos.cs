using System;
using System.Collections.Generic;
using GestorDeAtivos.Models;

namespace GestorDeAtivos.Services
{
    class AssetManager
    {
        private List<Asset> assets = new List<Asset>();
        private int nextId = 1;

        public void AddAsset(string name, string type, string status, string responsible)
        {
            Asset asset = new Asset();
            asset.Id = nextId;
            asset.Name = name;
            asset.Type = type;
            asset.Status = status;
            asset.Responsible = responsible;

            assets.Add(asset);
            nextId++;
        }

        public void RemoveAsset(int id)
        {
            Asset assetToRemove = null;

            foreach (Asset asset in assets)
            {
                if (asset.Id == id)
                {
                    assetToRemove = asset;
                    break;
                }
            }

            if (assetToRemove != null)
            {
                assets.Remove(assetToRemove);
                Console.WriteLine("Ativo removido com sucesso.");
            }
            else
            {
                Console.WriteLine("Ativo não encontrado.");
            }
        }

        public void ListAssets()
        {
            if (assets.Count == 0)
            {
                Console.WriteLine("Nenhum ativo cadastrado.");
                return;
            }

            foreach (Asset asset in assets)
            {
                Console.WriteLine(
                    $"ID: {asset.Id} | Nome: {asset.Name} | Tipo: {asset.Type} | Status: {asset.Status} | Responsável: {asset.Responsible}"
                );
            }
        }
    }
}
