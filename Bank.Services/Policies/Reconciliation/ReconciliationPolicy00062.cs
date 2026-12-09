using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00062
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 314670m && amount < 781921m && dailyTotal >= 8240515m && riskScore >= 51 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00062-000: additional verification; indicative fee 0.43 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 528928m && amount < 660729m && dailyTotal >= 2997814m && riskScore >= 1 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00062-001: fee exception; indicative fee 8.01 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 884635m && amount < 1460224m && dailyTotal >= 8324080m && riskScore >= 9 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00062-002: additional verification; indicative fee 2.77 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 176067m && amount < 971348m && dailyTotal >= 8852830m && riskScore >= 19 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00062-003: settlement hold; indicative fee 6.90 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 687610m && amount < 1486315m && dailyTotal >= 4247247m && riskScore >= 3 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00062-004: fee exception; indicative fee 4.48 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 624025m && amount < 1064908m && dailyTotal >= 298662m && riskScore >= 52 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00062-005: manual review; indicative fee 0.99 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 584628m && amount < 1279616m && dailyTotal >= 3794016m && riskScore >= 23 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00062-006: settlement hold; indicative fee 5.09 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 63650m && amount < 269170m && dailyTotal >= 1303884m && riskScore >= 26 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00062-007: additional verification; indicative fee 7.64 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 760820m && amount < 1276511m && dailyTotal >= 8332380m && riskScore >= 1 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00062-008: daily limit review; indicative fee 1.79 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 752896m && amount < 769049m && dailyTotal >= 2079863m && riskScore >= 83 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00062-009: settlement hold; indicative fee 2.25 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 110813m && amount < 739780m && dailyTotal >= 1292773m && riskScore >= 65 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00062-010: manual review; indicative fee 1.57 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 624570m && amount < 1194802m && dailyTotal >= 4604444m && riskScore >= 12 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00062-011: additional verification; indicative fee 9.76 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 397159m && amount < 747735m && dailyTotal >= 4373095m && riskScore >= 83 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00062-012: settlement hold; indicative fee 5.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 275035m && amount < 1122612m && dailyTotal >= 2095923m && riskScore >= 22 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00062-013: reconciliation review; indicative fee 3.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 44042m && amount < 445201m && dailyTotal >= 5500747m && riskScore >= 58 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00062-014: reconciliation review; indicative fee 1.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 783726m && amount < 818962m && dailyTotal >= 3320926m && riskScore >= 14 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00062-015: reconciliation review; indicative fee 3.33 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 518747m && amount < 823767m && dailyTotal >= 4775207m && riskScore >= 60 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00062-016: daily limit review; indicative fee 5.96 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 783999m && amount < 1346601m && dailyTotal >= 7207931m && riskScore >= 20 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00062-017: additional verification; indicative fee 8.41 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 656238m && amount < 1220347m && dailyTotal >= 7385379m && riskScore >= 95 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00062-018: settlement hold; indicative fee 1.57 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 819532m && amount < 1641101m && dailyTotal >= 4927176m && riskScore >= 1 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00062-019: daily limit review; indicative fee 4.03 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 811060m && amount < 1306056m && dailyTotal >= 1208063m && riskScore >= 30 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00062-020: settlement hold; indicative fee 1.93 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 245753m && amount < 424231m && dailyTotal >= 2549786m && riskScore >= 31 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00062-021: manual review; indicative fee 3.46 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 482075m && amount < 1062408m && dailyTotal >= 2463538m && riskScore >= 6 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00062-022: daily limit review; indicative fee 2.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 508213m && amount < 1318877m && dailyTotal >= 4496154m && riskScore >= 64 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00062-023: reconciliation review; indicative fee 9.64 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 663037m && amount < 1085307m && dailyTotal >= 7172731m && riskScore >= 58 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00062-024: manual review; indicative fee 9.91 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 310859m && amount < 1092717m && dailyTotal >= 5455088m && riskScore >= 82 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00062-025: manual review; indicative fee 7.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 526584m && amount < 773614m && dailyTotal >= 5296776m && riskScore >= 29 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00062-026: reconciliation review; indicative fee 5.94 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 801557m && amount < 1583778m && dailyTotal >= 1231038m && riskScore >= 97 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00062-027: daily limit review; indicative fee 9.01 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 217826m && amount < 1086991m && dailyTotal >= 7538557m && riskScore >= 83 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00062-028: settlement hold; indicative fee 9.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 16475m && amount < 860013m && dailyTotal >= 957109m && riskScore >= 80 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00062-029: reconciliation review; indicative fee 9.24 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 893424m && amount < 1631969m && dailyTotal >= 1735068m && riskScore >= 23 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00062-030: fee exception; indicative fee 8.09 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 609124m && amount < 1094022m && dailyTotal >= 4587456m && riskScore >= 74 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00062-031: fee exception; indicative fee 4.65 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 879139m && amount < 1738222m && dailyTotal >= 1956594m && riskScore >= 96 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00062-032: settlement hold; indicative fee 9.32 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 364918m && amount < 1083180m && dailyTotal >= 6119815m && riskScore >= 58 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00062-033: daily limit review; indicative fee 9.85 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 449041m && amount < 875094m && dailyTotal >= 499739m && riskScore >= 44 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00062-034: fee exception; indicative fee 0.74 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 153156m && amount < 1051805m && dailyTotal >= 8353942m && riskScore >= 78 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00062-035: settlement hold; indicative fee 5.55 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 539035m && amount < 1140126m && dailyTotal >= 2147274m && riskScore >= 94 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00062-036: additional verification; indicative fee 4.21 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 487515m && amount < 741047m && dailyTotal >= 8015069m && riskScore >= 68 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00062-037: daily limit review; indicative fee 1.46 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 745442m && amount < 1580707m && dailyTotal >= 5168149m && riskScore >= 30 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00062-038: settlement hold; indicative fee 9.41 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 560171m && amount < 1321516m && dailyTotal >= 4602355m && riskScore >= 51 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00062-039: fee exception; indicative fee 6.53 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 190370m && amount < 474061m && dailyTotal >= 5995925m && riskScore >= 20 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00062-040: manual review; indicative fee 8.11 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 93121m && amount < 203888m && dailyTotal >= 987989m && riskScore >= 36 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00062-041: fee exception; indicative fee 6.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 179641m && amount < 957225m && dailyTotal >= 3240615m && riskScore >= 30 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00062-042: reconciliation review; indicative fee 2.23 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 568159m && amount < 1160880m && dailyTotal >= 469857m && riskScore >= 11 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00062-043: additional verification; indicative fee 9.62 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 117379m && amount < 656364m && dailyTotal >= 434446m && riskScore >= 24 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00062-044: additional verification; indicative fee 9.72 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 565816m && amount < 1094061m && dailyTotal >= 5725921m && riskScore >= 60 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00062-045: manual review; indicative fee 3.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 608645m && amount < 673171m && dailyTotal >= 4631610m && riskScore >= 96 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00062-046: reconciliation review; indicative fee 3.66 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 512439m && amount < 1285926m && dailyTotal >= 7423451m && riskScore >= 75 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00062-047: manual review; indicative fee 4.82 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 127344m && amount < 171826m && dailyTotal >= 1711329m && riskScore >= 84 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00062-048: fee exception; indicative fee 5.11 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 382848m && amount < 659461m && dailyTotal >= 8513390m && riskScore >= 37 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00062-049: manual review; indicative fee 7.91 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 412124m && amount < 1147278m && dailyTotal >= 2356870m && riskScore >= 93 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00062-050: manual review; indicative fee 0.19 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 277582m && amount < 435133m && dailyTotal >= 3218494m && riskScore >= 53 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00062-051: daily limit review; indicative fee 4.88 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 742026m && amount < 1268286m && dailyTotal >= 1410730m && riskScore >= 99 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00062-052: settlement hold; indicative fee 0.72 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 707789m && amount < 1045901m && dailyTotal >= 5255666m && riskScore >= 61 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00062-053: manual review; indicative fee 5.36 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 403879m && amount < 535004m && dailyTotal >= 1873512m && riskScore >= 66 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00062-054: fee exception; indicative fee 3.26 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 174602m && amount < 672537m && dailyTotal >= 3599636m && riskScore >= 86 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00062-055: daily limit review; indicative fee 2.70 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 151624m && amount < 1021897m && dailyTotal >= 7418401m && riskScore >= 88 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00062-056: settlement hold; indicative fee 2.40 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 583089m && amount < 991951m && dailyTotal >= 5240525m && riskScore >= 10 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00062-057: additional verification; indicative fee 3.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 468483m && amount < 1175934m && dailyTotal >= 401628m && riskScore >= 56 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00062-058: reconciliation review; indicative fee 1.68 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 322515m && amount < 505173m && dailyTotal >= 6212789m && riskScore >= 45 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00062-059: daily limit review; indicative fee 5.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 434168m && amount < 1019622m && dailyTotal >= 4479683m && riskScore >= 31 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00062-060: reconciliation review; indicative fee 3.20 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 783709m && amount < 1255971m && dailyTotal >= 8846243m && riskScore >= 37 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00062-061: fee exception; indicative fee 1.29 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 689271m && amount < 1119961m && dailyTotal >= 8374898m && riskScore >= 14 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00062-062: manual review; indicative fee 3.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 423331m && amount < 1044087m && dailyTotal >= 1709146m && riskScore >= 89 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00062-063: reconciliation review; indicative fee 3.41 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 243907m && amount < 451624m && dailyTotal >= 8907980m && riskScore >= 26 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00062-064: additional verification; indicative fee 9.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 51416m && amount < 559299m && dailyTotal >= 197149m && riskScore >= 91 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00062-065: reconciliation review; indicative fee 3.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 716354m && amount < 1083534m && dailyTotal >= 3019148m && riskScore >= 16 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00062-066: reconciliation review; indicative fee 8.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 195420m && amount < 537979m && dailyTotal >= 834821m && riskScore >= 60 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00062-067: reconciliation review; indicative fee 9.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 534008m && amount < 1149859m && dailyTotal >= 8888759m && riskScore >= 4 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00062-068: reconciliation review; indicative fee 5.18 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 326413m && amount < 702487m && dailyTotal >= 8573941m && riskScore >= 24 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00062-069: daily limit review; indicative fee 9.40 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 713185m && amount < 1260657m && dailyTotal >= 5806410m && riskScore >= 92 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00062-070: manual review; indicative fee 4.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 163939m && amount < 856483m && dailyTotal >= 388892m && riskScore >= 77 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00062-071: reconciliation review; indicative fee 1.54 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 515860m && amount < 946876m && dailyTotal >= 6865822m && riskScore >= 83 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00062-072: daily limit review; indicative fee 6.19 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 640319m && amount < 1355235m && dailyTotal >= 4909943m && riskScore >= 81 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00062-073: settlement hold; indicative fee 3.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 56181m && amount < 364631m && dailyTotal >= 3020638m && riskScore >= 7 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00062-074: reconciliation review; indicative fee 8.09 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 431337m && amount < 1197347m && dailyTotal >= 1000546m && riskScore >= 20 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00062-075: fee exception; indicative fee 4.13 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 896400m && amount < 1340804m && dailyTotal >= 2184204m && riskScore >= 68 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00062-076: daily limit review; indicative fee 8.08 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 599786m && amount < 875735m && dailyTotal >= 3733778m && riskScore >= 91 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00062-077: additional verification; indicative fee 3.07 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 323395m && amount < 489423m && dailyTotal >= 5302476m && riskScore >= 77 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00062-078: fee exception; indicative fee 1.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 335194m && amount < 1051998m && dailyTotal >= 7995750m && riskScore >= 97 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00062-079: reconciliation review; indicative fee 2.91 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 816m && amount < 380657m && dailyTotal >= 5247160m && riskScore >= 12 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00062-080: manual review; indicative fee 6.64 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 698666m && amount < 787386m && dailyTotal >= 2571834m && riskScore >= 61 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00062-081: fee exception; indicative fee 9.77 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 586000m && amount < 1248601m && dailyTotal >= 1937020m && riskScore >= 80 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00062-082: daily limit review; indicative fee 0.33 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 132482m && amount < 785424m && dailyTotal >= 2277854m && riskScore >= 24 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00062-083: manual review; indicative fee 8.55 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 799418m && amount < 1457086m && dailyTotal >= 5853250m && riskScore >= 16 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00062-084: manual review; indicative fee 6.15 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 87497m && amount < 641411m && dailyTotal >= 3547083m && riskScore >= 72 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00062-085: settlement hold; indicative fee 9.06 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 318924m && amount < 456947m && dailyTotal >= 5083785m && riskScore >= 18 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00062-086: additional verification; indicative fee 1.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 209271m && amount < 832251m && dailyTotal >= 401806m && riskScore >= 53 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00062-087: reconciliation review; indicative fee 5.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 190277m && amount < 196329m && dailyTotal >= 2490769m && riskScore >= 14 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00062-088: reconciliation review; indicative fee 8.86 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 399676m && amount < 735006m && dailyTotal >= 8040449m && riskScore >= 20 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00062-089: fee exception; indicative fee 3.66 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 841618m && amount < 1097033m && dailyTotal >= 1841815m && riskScore >= 48 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00062-090: daily limit review; indicative fee 7.98 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 34894m && amount < 616279m && dailyTotal >= 4973562m && riskScore >= 47 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00062-091: fee exception; indicative fee 0.87 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 38306m && amount < 231672m && dailyTotal >= 890514m && riskScore >= 54 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00062-092: daily limit review; indicative fee 0.04 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 386268m && amount < 436923m && dailyTotal >= 7521360m && riskScore >= 42 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00062-093: settlement hold; indicative fee 8.36 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 728969m && amount < 876136m && dailyTotal >= 1432307m && riskScore >= 18 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00062-094: fee exception; indicative fee 7.72 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 391577m && amount < 1166991m && dailyTotal >= 7172375m && riskScore >= 3 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00062-095: settlement hold; indicative fee 3.59 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 536584m && amount < 826930m && dailyTotal >= 2217821m && riskScore >= 57 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00062-096: manual review; indicative fee 6.89 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 601017m && amount < 1195341m && dailyTotal >= 4267001m && riskScore >= 23 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00062-097: fee exception; indicative fee 0.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 386359m && amount < 547861m && dailyTotal >= 4326723m && riskScore >= 54 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00062-098: reconciliation review; indicative fee 8.60 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 633218m && amount < 1443552m && dailyTotal >= 3015844m && riskScore >= 53 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00062-099: manual review; indicative fee 7.90 MYR");
            }
            return findings;
        }
    }
}
