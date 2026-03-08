using DitchCode.MudClient.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DitchCode.MudClient.Data
{
    internal class SampleData
    {
        private void InitializeSampleData()
        {
            var folder1 = new FolderItem("Speekwalks");
            folder1.Children.Add(new FileItem("milarbor-to-mydgaard.json"));
            folder1.Children.Add(new FileItem("mydgaard-to-port.json"));

            var folder2 = new FolderItem("Profiles");
            folder2.Children.Add(new FileItem("bruhn.json"));
            folder2.Children.Add(new FileItem("wyst.json"));
            folder2.Children.Add(new FileItem("mesmerelda the most fabulous.json"));
            folder2.Children.Add(new FileItem("ryyo.json"));
            folder2.Children.Add(new FileItem("eldritch.json"));


            var folder3 = new FolderItem("Inventory");
            folder3.Children.Add(new FileItem("lights.json"));
            folder3.Children.Add(new FileItem("head.json"));
            folder3.Children.Add(new FileItem("eyes.json"));
            folder3.Children.Add(new FileItem("neck.json"));
            folder3.Children.Add(new FileItem("ears.json"));
            folder3.Children.Add(new FileItem("body.json"));
            folder3.Children.Add(new FileItem("about_body.json"));
            folder3.Children.Add(new FileItem("arms.json"));
            folder3.Children.Add(new FileItem("hands.json"));
            folder3.Children.Add(new FileItem("wrist.json"));
            folder3.Children.Add(new FileItem("fingers.json"));
            folder3.Children.Add(new FileItem("waist.json"));
            folder3.Children.Add(new FileItem("legs.json"));
            folder3.Children.Add(new FileItem("feet.json"));
            folder3.Children.Add(new FileItem("shield.json"));
            folder3.Children.Add(new FileItem("throwable.json"));
            folder3.Children.Add(new FileItem("wands.json"));
            folder3.Children.Add(new FileItem("potions.json"));
            folder3.Children.Add(new FileItem("scrolls.json"));
            folder3.Children.Add(new FileItem("staves.json"));
            folder3.Children.Add(new FileItem("instruments.json"));
            folder3.Children.Add(new FileItem("containers.json"));
            folder3.Children.Add(new FileItem("drink_containers.json"));
            folder3.Children.Add(new FileItem("boats.json"));
            folder3.Children.Add(new FileItem("pills.json"));
            folder3.Children.Add(new FileItem("food.json"));
            folder3.Children.Add(new FileItem("trash.json"));
            folder3.Children.Add(new FileItem("treasure.json"));
            folder3.Children.Add(new FileItem("other.json"));
            folder3.Children.Add(new FileItem("lights.json"));
            folder3.Children.Add(new FileItem("weapons.json"));

            var folder4 = new FolderItem("Notes");
            folder4.Children.Add(new FileItem("milarbor.md"));
            folder4.Children.Add(new FileItem("mydgaard.md"));

            var folder5 = new FolderItem("Maps");
            folder5.Children.Add(new FileItem("milarbor.map"));
            folder5.Children.Add(new FileItem("mydgaard.map"));


        }

    }
}
