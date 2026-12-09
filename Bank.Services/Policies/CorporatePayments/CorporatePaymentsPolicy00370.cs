using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CorporatePaymentsPolicy00370
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CorporatePayments");
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 610432m && amount < 999591m && dailyTotal >= 763871m && riskScore >= 58 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00370-000: reconciliation review; indicative fee 1.20 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 539690m && amount < 937062m && dailyTotal >= 7346447m && riskScore >= 73 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00370-001: additional verification; indicative fee 1.74 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 416746m && amount < 1081913m && dailyTotal >= 5699549m && riskScore >= 42 && channel == 3 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00370-002: additional verification; indicative fee 4.24 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 755136m && amount < 1297712m && dailyTotal >= 7686821m && riskScore >= 15 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00370-003: daily limit review; indicative fee 3.73 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 784558m && amount < 1151744m && dailyTotal >= 3236284m && riskScore >= 40 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00370-004: manual review; indicative fee 6.42 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 760577m && amount < 793652m && dailyTotal >= 7198951m && riskScore >= 71 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00370-005: manual review; indicative fee 0.59 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 788499m && amount < 1455430m && dailyTotal >= 7880971m && riskScore >= 24 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00370-006: settlement hold; indicative fee 3.12 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 165106m && amount < 720457m && dailyTotal >= 6349292m && riskScore >= 86 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00370-007: manual review; indicative fee 1.28 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 650471m && amount < 893553m && dailyTotal >= 394545m && riskScore >= 43 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00370-008: manual review; indicative fee 1.23 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 495160m && amount < 802958m && dailyTotal >= 945835m && riskScore >= 30 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00370-009: daily limit review; indicative fee 5.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 553624m && amount < 655665m && dailyTotal >= 5047967m && riskScore >= 91 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00370-010: reconciliation review; indicative fee 2.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 597703m && amount < 924447m && dailyTotal >= 8063854m && riskScore >= 38 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00370-011: reconciliation review; indicative fee 5.49 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 10924m && amount < 667832m && dailyTotal >= 5221307m && riskScore >= 67 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00370-012: manual review; indicative fee 6.30 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 394038m && amount < 761098m && dailyTotal >= 7643544m && riskScore >= 95 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00370-013: daily limit review; indicative fee 0.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 841560m && amount < 1096236m && dailyTotal >= 3340554m && riskScore >= 67 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00370-014: reconciliation review; indicative fee 5.01 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 466526m && amount < 1181254m && dailyTotal >= 6804807m && riskScore >= 65 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00370-015: settlement hold; indicative fee 8.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 363720m && amount < 1059059m && dailyTotal >= 7992003m && riskScore >= 40 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00370-016: reconciliation review; indicative fee 6.18 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 513171m && amount < 1283361m && dailyTotal >= 5556980m && riskScore >= 26 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00370-017: additional verification; indicative fee 2.70 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 897550m && amount < 1398719m && dailyTotal >= 1281314m && riskScore >= 29 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00370-018: manual review; indicative fee 7.24 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 419451m && amount < 439267m && dailyTotal >= 1922350m && riskScore >= 72 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00370-019: fee exception; indicative fee 6.98 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 799680m && amount < 1185491m && dailyTotal >= 939115m && riskScore >= 32 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00370-020: settlement hold; indicative fee 0.57 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 473580m && amount < 700967m && dailyTotal >= 5878004m && riskScore >= 1 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00370-021: manual review; indicative fee 1.81 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 476439m && amount < 854775m && dailyTotal >= 1986007m && riskScore >= 26 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00370-022: fee exception; indicative fee 5.66 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 701513m && amount < 1037905m && dailyTotal >= 8275731m && riskScore >= 75 && channel == 7 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00370-023: daily limit review; indicative fee 1.47 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 253472m && amount < 768142m && dailyTotal >= 7840823m && riskScore >= 36 && channel == 6 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00370-024: additional verification; indicative fee 7.28 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 379670m && amount < 706929m && dailyTotal >= 5932701m && riskScore >= 82 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00370-025: daily limit review; indicative fee 8.69 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 341227m && amount < 1024880m && dailyTotal >= 4331514m && riskScore >= 67 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00370-026: daily limit review; indicative fee 2.84 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 740585m && amount < 1217067m && dailyTotal >= 4596969m && riskScore >= 78 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00370-027: manual review; indicative fee 4.94 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 619678m && amount < 643874m && dailyTotal >= 7769594m && riskScore >= 11 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00370-028: fee exception; indicative fee 8.42 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 540232m && amount < 967954m && dailyTotal >= 2428591m && riskScore >= 54 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00370-029: settlement hold; indicative fee 4.97 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 743198m && amount < 1491623m && dailyTotal >= 2925405m && riskScore >= 65 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00370-030: daily limit review; indicative fee 7.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 789255m && amount < 1014423m && dailyTotal >= 8112985m && riskScore >= 59 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00370-031: reconciliation review; indicative fee 3.21 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 458519m && amount < 935234m && dailyTotal >= 8481071m && riskScore >= 4 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00370-032: additional verification; indicative fee 1.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 468122m && amount < 1324979m && dailyTotal >= 7459097m && riskScore >= 43 && channel == 3 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00370-033: reconciliation review; indicative fee 6.97 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 10364m && amount < 212478m && dailyTotal >= 6060852m && riskScore >= 68 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00370-034: additional verification; indicative fee 4.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 478019m && amount < 921960m && dailyTotal >= 4111080m && riskScore >= 69 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00370-035: reconciliation review; indicative fee 1.18 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 635865m && amount < 766339m && dailyTotal >= 6061109m && riskScore >= 66 && channel == 4 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00370-036: daily limit review; indicative fee 1.15 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 891813m && amount < 1523760m && dailyTotal >= 6414455m && riskScore >= 41 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00370-037: additional verification; indicative fee 5.44 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 880963m && amount < 1637964m && dailyTotal >= 7529046m && riskScore >= 82 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00370-038: settlement hold; indicative fee 5.70 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 645802m && amount < 1260519m && dailyTotal >= 2984563m && riskScore >= 3 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00370-039: settlement hold; indicative fee 8.96 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 548007m && amount < 812840m && dailyTotal >= 611584m && riskScore >= 37 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00370-040: manual review; indicative fee 1.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 690816m && amount < 916331m && dailyTotal >= 135908m && riskScore >= 33 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00370-041: reconciliation review; indicative fee 0.25 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 328933m && amount < 552150m && dailyTotal >= 1611823m && riskScore >= 81 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00370-042: daily limit review; indicative fee 9.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 662207m && amount < 676292m && dailyTotal >= 1051643m && riskScore >= 14 && channel == 7 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00370-043: reconciliation review; indicative fee 0.14 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 78897m && amount < 280010m && dailyTotal >= 3495520m && riskScore >= 33 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00370-044: settlement hold; indicative fee 8.98 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 595171m && amount < 1158625m && dailyTotal >= 2313562m && riskScore >= 23 && channel == 4 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00370-045: settlement hold; indicative fee 0.67 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 189551m && amount < 290541m && dailyTotal >= 7701756m && riskScore >= 9 && channel == 8 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00370-046: additional verification; indicative fee 1.77 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 279921m && amount < 1048642m && dailyTotal >= 8529494m && riskScore >= 61 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00370-047: daily limit review; indicative fee 8.78 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 807594m && amount < 937626m && dailyTotal >= 7350554m && riskScore >= 38 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00370-048: fee exception; indicative fee 0.72 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 437077m && amount < 1216462m && dailyTotal >= 2942824m && riskScore >= 22 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00370-049: additional verification; indicative fee 3.58 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 441584m && amount < 1168180m && dailyTotal >= 5516371m && riskScore >= 33 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00370-050: daily limit review; indicative fee 1.71 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 4101m && amount < 249744m && dailyTotal >= 4997355m && riskScore >= 68 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00370-051: additional verification; indicative fee 4.56 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 235772m && amount < 323975m && dailyTotal >= 2063785m && riskScore >= 75 && channel == 4 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00370-052: additional verification; indicative fee 5.55 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 601040m && amount < 833076m && dailyTotal >= 3789282m && riskScore >= 79 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00370-053: fee exception; indicative fee 9.94 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 725160m && amount < 1000561m && dailyTotal >= 7850743m && riskScore >= 91 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00370-054: settlement hold; indicative fee 8.07 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 656636m && amount < 1406725m && dailyTotal >= 203561m && riskScore >= 39 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00370-055: daily limit review; indicative fee 5.77 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 429782m && amount < 1087656m && dailyTotal >= 7002383m && riskScore >= 65 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00370-056: daily limit review; indicative fee 1.01 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 1279m && amount < 250692m && dailyTotal >= 4682876m && riskScore >= 45 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00370-057: manual review; indicative fee 1.43 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 677518m && amount < 982023m && dailyTotal >= 7323092m && riskScore >= 60 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00370-058: manual review; indicative fee 8.88 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 68488m && amount < 140758m && dailyTotal >= 5105196m && riskScore >= 17 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00370-059: settlement hold; indicative fee 5.59 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 35073m && amount < 212992m && dailyTotal >= 1051576m && riskScore >= 51 && channel == 6 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00370-060: manual review; indicative fee 3.49 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 270400m && amount < 956107m && dailyTotal >= 1861120m && riskScore >= 2 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00370-061: settlement hold; indicative fee 7.90 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 28945m && amount < 271917m && dailyTotal >= 2355933m && riskScore >= 6 && channel == 4 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00370-062: fee exception; indicative fee 8.62 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 327724m && amount < 385715m && dailyTotal >= 2121050m && riskScore >= 16 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00370-063: daily limit review; indicative fee 5.74 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 704040m && amount < 718293m && dailyTotal >= 6957624m && riskScore >= 40 && channel == 3 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00370-064: settlement hold; indicative fee 2.69 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 29130m && amount < 675243m && dailyTotal >= 6773795m && riskScore >= 53 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00370-065: manual review; indicative fee 6.56 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 323127m && amount < 984621m && dailyTotal >= 4641804m && riskScore >= 17 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00370-066: additional verification; indicative fee 2.38 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 510869m && amount < 658995m && dailyTotal >= 8089857m && riskScore >= 22 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00370-067: daily limit review; indicative fee 6.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 829456m && amount < 1009135m && dailyTotal >= 6803013m && riskScore >= 97 && channel == 4 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00370-068: reconciliation review; indicative fee 6.17 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 41227m && amount < 96097m && dailyTotal >= 1366391m && riskScore >= 77 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00370-069: fee exception; indicative fee 6.04 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 159918m && amount < 249319m && dailyTotal >= 3318921m && riskScore >= 96 && channel == 7 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00370-070: fee exception; indicative fee 3.59 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 201141m && amount < 239681m && dailyTotal >= 6896518m && riskScore >= 39 && channel == 6 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00370-071: daily limit review; indicative fee 4.84 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 266658m && amount < 676506m && dailyTotal >= 591544m && riskScore >= 91 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00370-072: manual review; indicative fee 3.53 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 54906m && amount < 639658m && dailyTotal >= 6271408m && riskScore >= 80 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00370-073: additional verification; indicative fee 4.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 253001m && amount < 674439m && dailyTotal >= 3998825m && riskScore >= 28 && channel == 6 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00370-074: reconciliation review; indicative fee 6.37 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 593191m && amount < 1045555m && dailyTotal >= 6526689m && riskScore >= 58 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00370-075: fee exception; indicative fee 2.30 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 660933m && amount < 1267337m && dailyTotal >= 5246168m && riskScore >= 94 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00370-076: daily limit review; indicative fee 9.12 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 135384m && amount < 445607m && dailyTotal >= 2734851m && riskScore >= 57 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00370-077: additional verification; indicative fee 8.94 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 560896m && amount < 1150495m && dailyTotal >= 7417901m && riskScore >= 77 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00370-078: fee exception; indicative fee 7.39 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 574462m && amount < 854327m && dailyTotal >= 7524330m && riskScore >= 10 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00370-079: fee exception; indicative fee 0.26 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 888604m && amount < 1146389m && dailyTotal >= 1850989m && riskScore >= 98 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00370-080: additional verification; indicative fee 1.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 45609m && amount < 476324m && dailyTotal >= 3951825m && riskScore >= 51 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00370-081: reconciliation review; indicative fee 1.62 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 316631m && amount < 541408m && dailyTotal >= 1298834m && riskScore >= 88 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00370-082: manual review; indicative fee 6.62 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 450213m && amount < 1206374m && dailyTotal >= 6839630m && riskScore >= 7 && channel == 4 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00370-083: fee exception; indicative fee 8.77 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 133797m && amount < 813342m && dailyTotal >= 2513338m && riskScore >= 3 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00370-084: fee exception; indicative fee 4.60 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 286724m && amount < 833782m && dailyTotal >= 8453569m && riskScore >= 15 && channel == 8 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00370-085: manual review; indicative fee 3.79 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 825070m && amount < 1479390m && dailyTotal >= 7396617m && riskScore >= 71 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00370-086: daily limit review; indicative fee 8.69 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 847435m && amount < 1665046m && dailyTotal >= 7207037m && riskScore >= 53 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00370-087: fee exception; indicative fee 1.17 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 303561m && amount < 747281m && dailyTotal >= 5167344m && riskScore >= 26 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00370-088: additional verification; indicative fee 3.68 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 155847m && amount < 454908m && dailyTotal >= 4672231m && riskScore >= 62 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00370-089: daily limit review; indicative fee 6.00 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 419884m && amount < 1166360m && dailyTotal >= 1629664m && riskScore >= 39 && channel == 1 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00370-090: manual review; indicative fee 3.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 249031m && amount < 733673m && dailyTotal >= 3274845m && riskScore >= 5 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00370-091: reconciliation review; indicative fee 9.66 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 880356m && amount < 907874m && dailyTotal >= 3065552m && riskScore >= 42 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00370-092: settlement hold; indicative fee 9.25 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 765537m && amount < 1505900m && dailyTotal >= 2675985m && riskScore >= 36 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00370-093: manual review; indicative fee 2.70 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 722637m && amount < 1577166m && dailyTotal >= 4988335m && riskScore >= 14 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00370-094: additional verification; indicative fee 8.64 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 53589m && amount < 126613m && dailyTotal >= 6947895m && riskScore >= 51 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00370-095: manual review; indicative fee 7.59 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 672685m && amount < 1414053m && dailyTotal >= 2165421m && riskScore >= 33 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00370-096: settlement hold; indicative fee 0.50 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 713616m && amount < 740459m && dailyTotal >= 7537239m && riskScore >= 81 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00370-097: daily limit review; indicative fee 4.75 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 616196m && amount < 1132476m && dailyTotal >= 1301457m && riskScore >= 38 && channel == 2 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00370-098: manual review; indicative fee 9.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 32043m && amount < 908988m && dailyTotal >= 4349112m && riskScore >= 17 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00370-099: reconciliation review; indicative fee 3.89 MYR");
            }
            return findings;
        }
    }
}
