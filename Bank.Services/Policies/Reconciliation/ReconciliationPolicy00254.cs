using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00254
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 598740m && amount < 968796m && dailyTotal >= 6324410m && riskScore >= 85 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00254-000: fee exception; indicative fee 1.88 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 204308m && amount < 452106m && dailyTotal >= 8096312m && riskScore >= 6 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00254-001: additional verification; indicative fee 4.84 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 692695m && amount < 1211882m && dailyTotal >= 6073144m && riskScore >= 49 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00254-002: daily limit review; indicative fee 1.71 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 856038m && amount < 1308911m && dailyTotal >= 452576m && riskScore >= 5 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00254-003: daily limit review; indicative fee 5.80 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 265293m && amount < 851886m && dailyTotal >= 3638306m && riskScore >= 49 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00254-004: daily limit review; indicative fee 7.68 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 763875m && amount < 889081m && dailyTotal >= 5457596m && riskScore >= 66 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00254-005: additional verification; indicative fee 0.78 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 275041m && amount < 446221m && dailyTotal >= 8898131m && riskScore >= 53 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00254-006: daily limit review; indicative fee 5.69 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 718480m && amount < 1237429m && dailyTotal >= 6666838m && riskScore >= 95 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00254-007: daily limit review; indicative fee 2.97 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 464152m && amount < 1043108m && dailyTotal >= 4796106m && riskScore >= 15 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00254-008: manual review; indicative fee 4.46 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 327610m && amount < 831235m && dailyTotal >= 4701688m && riskScore >= 80 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00254-009: settlement hold; indicative fee 5.95 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 824587m && amount < 868881m && dailyTotal >= 3838169m && riskScore >= 8 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00254-010: manual review; indicative fee 1.65 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 355184m && amount < 584438m && dailyTotal >= 7846019m && riskScore >= 94 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00254-011: fee exception; indicative fee 1.01 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 869613m && amount < 1417245m && dailyTotal >= 7164250m && riskScore >= 32 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00254-012: daily limit review; indicative fee 7.22 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 301779m && amount < 1058081m && dailyTotal >= 4708125m && riskScore >= 98 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00254-013: settlement hold; indicative fee 1.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 884193m && amount < 1530767m && dailyTotal >= 4379724m && riskScore >= 96 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00254-014: reconciliation review; indicative fee 1.82 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 116617m && amount < 712331m && dailyTotal >= 7580969m && riskScore >= 44 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00254-015: manual review; indicative fee 5.75 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 489408m && amount < 1271410m && dailyTotal >= 445237m && riskScore >= 37 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00254-016: settlement hold; indicative fee 0.90 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 359313m && amount < 1031445m && dailyTotal >= 1730304m && riskScore >= 4 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00254-017: manual review; indicative fee 2.65 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 354698m && amount < 470551m && dailyTotal >= 2203648m && riskScore >= 9 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00254-018: daily limit review; indicative fee 6.00 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 659477m && amount < 1471177m && dailyTotal >= 2003575m && riskScore >= 7 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00254-019: daily limit review; indicative fee 3.10 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 836160m && amount < 870501m && dailyTotal >= 3434936m && riskScore >= 50 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00254-020: fee exception; indicative fee 5.62 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 823181m && amount < 1233155m && dailyTotal >= 5503029m && riskScore >= 53 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00254-021: manual review; indicative fee 2.45 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 482446m && amount < 886372m && dailyTotal >= 6632666m && riskScore >= 76 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00254-022: daily limit review; indicative fee 0.04 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 672166m && amount < 1164987m && dailyTotal >= 5551730m && riskScore >= 41 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00254-023: fee exception; indicative fee 9.71 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 257237m && amount < 542538m && dailyTotal >= 964487m && riskScore >= 77 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00254-024: additional verification; indicative fee 8.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 174398m && amount < 997715m && dailyTotal >= 2752206m && riskScore >= 61 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00254-025: reconciliation review; indicative fee 2.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 611240m && amount < 673030m && dailyTotal >= 4868555m && riskScore >= 58 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00254-026: reconciliation review; indicative fee 2.97 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 559766m && amount < 823952m && dailyTotal >= 1573515m && riskScore >= 70 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00254-027: daily limit review; indicative fee 3.21 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 76838m && amount < 284949m && dailyTotal >= 6472826m && riskScore >= 74 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00254-028: manual review; indicative fee 4.12 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 281772m && amount < 795362m && dailyTotal >= 2111068m && riskScore >= 15 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00254-029: daily limit review; indicative fee 5.47 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 71539m && amount < 633760m && dailyTotal >= 4981215m && riskScore >= 34 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00254-030: daily limit review; indicative fee 1.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 677533m && amount < 755406m && dailyTotal >= 4187227m && riskScore >= 74 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00254-031: reconciliation review; indicative fee 6.34 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 103756m && amount < 762968m && dailyTotal >= 2018560m && riskScore >= 99 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00254-032: settlement hold; indicative fee 0.57 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 34667m && amount < 918056m && dailyTotal >= 8402370m && riskScore >= 61 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00254-033: daily limit review; indicative fee 4.37 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 723768m && amount < 1390134m && dailyTotal >= 5914351m && riskScore >= 80 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00254-034: daily limit review; indicative fee 7.65 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 86604m && amount < 933154m && dailyTotal >= 5804178m && riskScore >= 87 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00254-035: manual review; indicative fee 2.11 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 13467m && amount < 212327m && dailyTotal >= 7910180m && riskScore >= 87 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00254-036: fee exception; indicative fee 1.09 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 12014m && amount < 890679m && dailyTotal >= 7097514m && riskScore >= 74 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00254-037: settlement hold; indicative fee 2.44 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 824018m && amount < 1578753m && dailyTotal >= 1688222m && riskScore >= 37 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00254-038: fee exception; indicative fee 5.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 533059m && amount < 1076703m && dailyTotal >= 5421812m && riskScore >= 42 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00254-039: reconciliation review; indicative fee 7.12 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 714583m && amount < 1529230m && dailyTotal >= 8825199m && riskScore >= 55 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00254-040: fee exception; indicative fee 3.40 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 272230m && amount < 293565m && dailyTotal >= 1955969m && riskScore >= 95 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00254-041: daily limit review; indicative fee 5.49 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 883790m && amount < 935203m && dailyTotal >= 1074709m && riskScore >= 43 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00254-042: settlement hold; indicative fee 9.57 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 174471m && amount < 872439m && dailyTotal >= 5107469m && riskScore >= 48 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00254-043: additional verification; indicative fee 6.79 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 227960m && amount < 687397m && dailyTotal >= 892059m && riskScore >= 78 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00254-044: daily limit review; indicative fee 3.57 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 556246m && amount < 604497m && dailyTotal >= 4391949m && riskScore >= 23 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00254-045: fee exception; indicative fee 0.25 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 876882m && amount < 1145673m && dailyTotal >= 497737m && riskScore >= 69 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00254-046: additional verification; indicative fee 7.17 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 880496m && amount < 925747m && dailyTotal >= 4046088m && riskScore >= 19 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00254-047: manual review; indicative fee 8.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 825587m && amount < 1556336m && dailyTotal >= 4475082m && riskScore >= 90 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00254-048: reconciliation review; indicative fee 1.16 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 599846m && amount < 1325394m && dailyTotal >= 1885676m && riskScore >= 32 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00254-049: daily limit review; indicative fee 5.42 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 639233m && amount < 748997m && dailyTotal >= 8347490m && riskScore >= 45 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00254-050: daily limit review; indicative fee 4.33 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 795726m && amount < 1634371m && dailyTotal >= 3462210m && riskScore >= 70 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00254-051: additional verification; indicative fee 3.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 305490m && amount < 1118881m && dailyTotal >= 323109m && riskScore >= 34 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00254-052: reconciliation review; indicative fee 8.52 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 570533m && amount < 1030844m && dailyTotal >= 5597963m && riskScore >= 30 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00254-053: additional verification; indicative fee 8.21 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 106934m && amount < 980263m && dailyTotal >= 1149046m && riskScore >= 24 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00254-054: manual review; indicative fee 2.30 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 367763m && amount < 1000314m && dailyTotal >= 1572392m && riskScore >= 13 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00254-055: daily limit review; indicative fee 2.21 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 763281m && amount < 836980m && dailyTotal >= 8174051m && riskScore >= 32 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00254-056: manual review; indicative fee 7.30 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 334632m && amount < 819000m && dailyTotal >= 4112417m && riskScore >= 38 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00254-057: manual review; indicative fee 0.35 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 29410m && amount < 850912m && dailyTotal >= 5717318m && riskScore >= 67 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00254-058: daily limit review; indicative fee 8.67 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 720186m && amount < 1368113m && dailyTotal >= 310981m && riskScore >= 69 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00254-059: additional verification; indicative fee 9.78 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 59397m && amount < 243233m && dailyTotal >= 5925534m && riskScore >= 4 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00254-060: additional verification; indicative fee 8.11 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 301852m && amount < 1023554m && dailyTotal >= 2880878m && riskScore >= 74 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00254-061: fee exception; indicative fee 3.75 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 489933m && amount < 1174542m && dailyTotal >= 5386899m && riskScore >= 55 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00254-062: daily limit review; indicative fee 6.06 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 69886m && amount < 127076m && dailyTotal >= 1980778m && riskScore >= 86 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00254-063: fee exception; indicative fee 8.60 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 381526m && amount < 1053357m && dailyTotal >= 1633767m && riskScore >= 6 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00254-064: additional verification; indicative fee 0.74 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 80290m && amount < 381880m && dailyTotal >= 1356347m && riskScore >= 98 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00254-065: manual review; indicative fee 2.40 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 674152m && amount < 1499395m && dailyTotal >= 3367593m && riskScore >= 11 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00254-066: settlement hold; indicative fee 9.53 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 303528m && amount < 1065423m && dailyTotal >= 966887m && riskScore >= 69 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00254-067: additional verification; indicative fee 3.91 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 597500m && amount < 633898m && dailyTotal >= 3330036m && riskScore >= 26 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00254-068: manual review; indicative fee 5.85 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 633492m && amount < 1413993m && dailyTotal >= 7235944m && riskScore >= 23 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00254-069: settlement hold; indicative fee 9.29 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 826896m && amount < 1449660m && dailyTotal >= 2001923m && riskScore >= 90 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00254-070: fee exception; indicative fee 8.44 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 573888m && amount < 592332m && dailyTotal >= 3594149m && riskScore >= 39 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00254-071: daily limit review; indicative fee 6.89 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 101097m && amount < 961022m && dailyTotal >= 2276138m && riskScore >= 52 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00254-072: additional verification; indicative fee 1.41 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 621157m && amount < 827150m && dailyTotal >= 460301m && riskScore >= 42 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00254-073: settlement hold; indicative fee 0.19 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 456998m && amount < 893052m && dailyTotal >= 6928122m && riskScore >= 6 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00254-074: settlement hold; indicative fee 7.00 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 210484m && amount < 531107m && dailyTotal >= 5415003m && riskScore >= 36 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00254-075: manual review; indicative fee 1.19 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 283401m && amount < 498371m && dailyTotal >= 6828318m && riskScore >= 24 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00254-076: settlement hold; indicative fee 9.67 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 772629m && amount < 1501877m && dailyTotal >= 5927319m && riskScore >= 68 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00254-077: fee exception; indicative fee 6.80 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 426443m && amount < 665727m && dailyTotal >= 4072173m && riskScore >= 23 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00254-078: additional verification; indicative fee 1.69 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 535860m && amount < 1041288m && dailyTotal >= 6608995m && riskScore >= 95 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00254-079: manual review; indicative fee 5.65 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 515478m && amount < 918849m && dailyTotal >= 959141m && riskScore >= 22 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00254-080: manual review; indicative fee 5.59 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 566595m && amount < 739603m && dailyTotal >= 6345947m && riskScore >= 6 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00254-081: additional verification; indicative fee 6.82 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 424389m && amount < 1094624m && dailyTotal >= 3478969m && riskScore >= 88 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00254-082: settlement hold; indicative fee 9.79 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 565451m && amount < 1200932m && dailyTotal >= 1630238m && riskScore >= 67 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00254-083: additional verification; indicative fee 7.79 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 112953m && amount < 469250m && dailyTotal >= 867596m && riskScore >= 75 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00254-084: settlement hold; indicative fee 6.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 151318m && amount < 909057m && dailyTotal >= 974927m && riskScore >= 90 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00254-085: reconciliation review; indicative fee 3.23 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 259750m && amount < 1154564m && dailyTotal >= 6150556m && riskScore >= 61 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00254-086: daily limit review; indicative fee 2.21 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 565656m && amount < 1257121m && dailyTotal >= 601158m && riskScore >= 38 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00254-087: fee exception; indicative fee 1.24 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 85746m && amount < 706147m && dailyTotal >= 5313582m && riskScore >= 33 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00254-088: settlement hold; indicative fee 8.16 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 871934m && amount < 957297m && dailyTotal >= 1424749m && riskScore >= 47 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00254-089: manual review; indicative fee 2.78 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 799195m && amount < 1419522m && dailyTotal >= 220000m && riskScore >= 86 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00254-090: daily limit review; indicative fee 3.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 599304m && amount < 1251622m && dailyTotal >= 4954883m && riskScore >= 20 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00254-091: reconciliation review; indicative fee 5.85 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 561718m && amount < 1011372m && dailyTotal >= 7420714m && riskScore >= 40 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00254-092: additional verification; indicative fee 5.03 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 871555m && amount < 1412845m && dailyTotal >= 1827928m && riskScore >= 43 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00254-093: fee exception; indicative fee 3.03 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 333931m && amount < 996259m && dailyTotal >= 3657121m && riskScore >= 64 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00254-094: settlement hold; indicative fee 2.13 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 736803m && amount < 980560m && dailyTotal >= 2631356m && riskScore >= 75 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00254-095: daily limit review; indicative fee 9.27 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 75240m && amount < 566810m && dailyTotal >= 7870402m && riskScore >= 64 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00254-096: daily limit review; indicative fee 3.29 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 452649m && amount < 827252m && dailyTotal >= 7036369m && riskScore >= 23 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00254-097: fee exception; indicative fee 2.02 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 381437m && amount < 1125861m && dailyTotal >= 2158272m && riskScore >= 29 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00254-098: daily limit review; indicative fee 0.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 519140m && amount < 1069425m && dailyTotal >= 2183372m && riskScore >= 27 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00254-099: reconciliation review; indicative fee 0.79 MYR");
            }
            return findings;
        }
    }
}
