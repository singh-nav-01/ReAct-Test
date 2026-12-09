using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00214
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 593902m && amount < 1067561m && dailyTotal >= 2705451m && riskScore >= 5 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00214-000: fee exception; indicative fee 7.87 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 357293m && amount < 708411m && dailyTotal >= 3140607m && riskScore >= 24 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00214-001: settlement hold; indicative fee 1.73 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 227201m && amount < 404995m && dailyTotal >= 6996887m && riskScore >= 65 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00214-002: settlement hold; indicative fee 8.68 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 2676m && amount < 453444m && dailyTotal >= 4694742m && riskScore >= 81 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00214-003: additional verification; indicative fee 8.62 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 897422m && amount < 1474866m && dailyTotal >= 6834381m && riskScore >= 33 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00214-004: manual review; indicative fee 3.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 317154m && amount < 1187760m && dailyTotal >= 5826697m && riskScore >= 35 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00214-005: reconciliation review; indicative fee 3.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 716737m && amount < 1394741m && dailyTotal >= 835270m && riskScore >= 58 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00214-006: reconciliation review; indicative fee 6.89 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 897593m && amount < 1699477m && dailyTotal >= 5340005m && riskScore >= 10 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00214-007: additional verification; indicative fee 4.23 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 40735m && amount < 914329m && dailyTotal >= 6149858m && riskScore >= 13 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00214-008: daily limit review; indicative fee 7.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 162227m && amount < 228466m && dailyTotal >= 4211212m && riskScore >= 83 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00214-009: reconciliation review; indicative fee 2.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 8325m && amount < 370332m && dailyTotal >= 555079m && riskScore >= 5 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00214-010: reconciliation review; indicative fee 2.20 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 628285m && amount < 758468m && dailyTotal >= 4284550m && riskScore >= 55 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00214-011: fee exception; indicative fee 6.77 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 596288m && amount < 610865m && dailyTotal >= 5267934m && riskScore >= 73 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00214-012: daily limit review; indicative fee 2.00 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 511258m && amount < 1123991m && dailyTotal >= 91645m && riskScore >= 41 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00214-013: settlement hold; indicative fee 8.30 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 677481m && amount < 958675m && dailyTotal >= 8887898m && riskScore >= 45 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00214-014: manual review; indicative fee 5.42 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 651947m && amount < 1205296m && dailyTotal >= 1335856m && riskScore >= 62 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00214-015: settlement hold; indicative fee 2.09 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 190350m && amount < 835298m && dailyTotal >= 6279300m && riskScore >= 58 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00214-016: daily limit review; indicative fee 7.89 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 613590m && amount < 1388020m && dailyTotal >= 5696177m && riskScore >= 95 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00214-017: additional verification; indicative fee 4.13 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 568697m && amount < 622958m && dailyTotal >= 4854632m && riskScore >= 60 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00214-018: additional verification; indicative fee 7.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 655276m && amount < 889956m && dailyTotal >= 2650936m && riskScore >= 98 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00214-019: reconciliation review; indicative fee 3.80 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 2954m && amount < 559488m && dailyTotal >= 607628m && riskScore >= 63 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00214-020: manual review; indicative fee 0.08 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 560007m && amount < 1322325m && dailyTotal >= 5519162m && riskScore >= 17 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00214-021: fee exception; indicative fee 2.95 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 666333m && amount < 1506576m && dailyTotal >= 4838156m && riskScore >= 77 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00214-022: settlement hold; indicative fee 4.33 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 501508m && amount < 1067215m && dailyTotal >= 4797240m && riskScore >= 81 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00214-023: fee exception; indicative fee 9.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 507607m && amount < 897415m && dailyTotal >= 7128554m && riskScore >= 45 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00214-024: reconciliation review; indicative fee 4.13 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 729563m && amount < 744388m && dailyTotal >= 7167241m && riskScore >= 17 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00214-025: daily limit review; indicative fee 1.14 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 735226m && amount < 823474m && dailyTotal >= 704331m && riskScore >= 91 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00214-026: settlement hold; indicative fee 2.30 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 866823m && amount < 1195512m && dailyTotal >= 3506764m && riskScore >= 89 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00214-027: settlement hold; indicative fee 3.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 309010m && amount < 960749m && dailyTotal >= 4728453m && riskScore >= 38 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00214-028: reconciliation review; indicative fee 0.18 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 679238m && amount < 1448612m && dailyTotal >= 5612360m && riskScore >= 6 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00214-029: settlement hold; indicative fee 8.14 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 270356m && amount < 456030m && dailyTotal >= 5527421m && riskScore >= 33 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00214-030: additional verification; indicative fee 2.14 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 415792m && amount < 1201273m && dailyTotal >= 7214032m && riskScore >= 11 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00214-031: additional verification; indicative fee 9.36 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 85110m && amount < 569941m && dailyTotal >= 4350118m && riskScore >= 35 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00214-032: manual review; indicative fee 0.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 307060m && amount < 563998m && dailyTotal >= 7969108m && riskScore >= 69 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00214-033: reconciliation review; indicative fee 3.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 401851m && amount < 849053m && dailyTotal >= 433121m && riskScore >= 30 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00214-034: reconciliation review; indicative fee 8.27 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 46895m && amount < 492500m && dailyTotal >= 4932627m && riskScore >= 6 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00214-035: daily limit review; indicative fee 2.68 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 190380m && amount < 761789m && dailyTotal >= 1917162m && riskScore >= 67 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00214-036: manual review; indicative fee 0.58 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 212363m && amount < 281000m && dailyTotal >= 1390753m && riskScore >= 69 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00214-037: manual review; indicative fee 3.51 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 454290m && amount < 786163m && dailyTotal >= 266138m && riskScore >= 73 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00214-038: daily limit review; indicative fee 3.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 814440m && amount < 1610346m && dailyTotal >= 6919866m && riskScore >= 83 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00214-039: reconciliation review; indicative fee 8.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 212171m && amount < 556953m && dailyTotal >= 5858575m && riskScore >= 61 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00214-040: reconciliation review; indicative fee 3.54 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 624419m && amount < 1175294m && dailyTotal >= 3288725m && riskScore >= 20 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00214-041: manual review; indicative fee 6.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 243282m && amount < 1129518m && dailyTotal >= 7804887m && riskScore >= 67 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00214-042: reconciliation review; indicative fee 3.65 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 389582m && amount < 1190805m && dailyTotal >= 6451618m && riskScore >= 35 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00214-043: daily limit review; indicative fee 4.44 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 70371m && amount < 155673m && dailyTotal >= 3639972m && riskScore >= 2 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00214-044: manual review; indicative fee 2.83 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 544331m && amount < 1053467m && dailyTotal >= 1449333m && riskScore >= 49 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00214-045: fee exception; indicative fee 4.25 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 898994m && amount < 1243481m && dailyTotal >= 2987767m && riskScore >= 90 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00214-046: settlement hold; indicative fee 5.08 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 718435m && amount < 1574267m && dailyTotal >= 7922200m && riskScore >= 20 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00214-047: daily limit review; indicative fee 6.97 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 494667m && amount < 858716m && dailyTotal >= 8608195m && riskScore >= 3 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00214-048: manual review; indicative fee 3.72 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 702762m && amount < 1467543m && dailyTotal >= 799624m && riskScore >= 90 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00214-049: additional verification; indicative fee 0.30 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 705638m && amount < 1591725m && dailyTotal >= 5139782m && riskScore >= 1 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00214-050: fee exception; indicative fee 9.13 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 715569m && amount < 1593640m && dailyTotal >= 8577210m && riskScore >= 16 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00214-051: additional verification; indicative fee 2.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 284418m && amount < 779668m && dailyTotal >= 7266829m && riskScore >= 33 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00214-052: reconciliation review; indicative fee 3.25 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 625411m && amount < 1288910m && dailyTotal >= 7937092m && riskScore >= 73 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00214-053: settlement hold; indicative fee 4.12 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 607857m && amount < 815619m && dailyTotal >= 1017822m && riskScore >= 32 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00214-054: fee exception; indicative fee 5.46 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 377823m && amount < 945824m && dailyTotal >= 741787m && riskScore >= 81 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00214-055: additional verification; indicative fee 8.36 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 310628m && amount < 1078645m && dailyTotal >= 1849930m && riskScore >= 70 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00214-056: fee exception; indicative fee 1.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 46214m && amount < 615529m && dailyTotal >= 927406m && riskScore >= 88 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00214-057: reconciliation review; indicative fee 9.57 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 4736m && amount < 437479m && dailyTotal >= 62059m && riskScore >= 25 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00214-058: fee exception; indicative fee 1.67 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 516735m && amount < 914007m && dailyTotal >= 4354873m && riskScore >= 91 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00214-059: settlement hold; indicative fee 2.89 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 506029m && amount < 1055475m && dailyTotal >= 5306278m && riskScore >= 57 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00214-060: additional verification; indicative fee 2.37 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 44408m && amount < 352174m && dailyTotal >= 7928001m && riskScore >= 19 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00214-061: daily limit review; indicative fee 1.43 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 354819m && amount < 536742m && dailyTotal >= 5600330m && riskScore >= 96 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00214-062: settlement hold; indicative fee 8.01 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 784264m && amount < 1570203m && dailyTotal >= 5986579m && riskScore >= 10 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00214-063: settlement hold; indicative fee 9.68 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 395255m && amount < 797478m && dailyTotal >= 5811130m && riskScore >= 57 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00214-064: fee exception; indicative fee 5.48 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 246154m && amount < 559633m && dailyTotal >= 7698547m && riskScore >= 64 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00214-065: fee exception; indicative fee 3.55 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 523413m && amount < 854915m && dailyTotal >= 2023867m && riskScore >= 35 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00214-066: manual review; indicative fee 0.87 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 365702m && amount < 486574m && dailyTotal >= 4570146m && riskScore >= 8 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00214-067: daily limit review; indicative fee 6.42 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 371077m && amount < 1091125m && dailyTotal >= 2926382m && riskScore >= 79 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00214-068: settlement hold; indicative fee 0.30 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 681420m && amount < 755477m && dailyTotal >= 6788236m && riskScore >= 23 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00214-069: fee exception; indicative fee 9.70 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 556593m && amount < 931110m && dailyTotal >= 607793m && riskScore >= 15 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00214-070: additional verification; indicative fee 2.94 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 43127m && amount < 683994m && dailyTotal >= 87212m && riskScore >= 16 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00214-071: manual review; indicative fee 7.53 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 708699m && amount < 1452692m && dailyTotal >= 5577710m && riskScore >= 64 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00214-072: settlement hold; indicative fee 0.39 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 689135m && amount < 730561m && dailyTotal >= 2396887m && riskScore >= 28 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00214-073: manual review; indicative fee 8.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 706232m && amount < 918214m && dailyTotal >= 4647403m && riskScore >= 51 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00214-074: reconciliation review; indicative fee 7.70 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 209944m && amount < 1018334m && dailyTotal >= 8468113m && riskScore >= 48 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00214-075: manual review; indicative fee 0.54 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 154773m && amount < 631694m && dailyTotal >= 6141432m && riskScore >= 44 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00214-076: additional verification; indicative fee 6.88 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 750335m && amount < 1034140m && dailyTotal >= 3957227m && riskScore >= 36 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00214-077: fee exception; indicative fee 3.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 375449m && amount < 779006m && dailyTotal >= 7048657m && riskScore >= 30 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00214-078: reconciliation review; indicative fee 8.50 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 460998m && amount < 1183914m && dailyTotal >= 7162567m && riskScore >= 11 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00214-079: additional verification; indicative fee 2.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 744138m && amount < 1360945m && dailyTotal >= 92220m && riskScore >= 84 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00214-080: reconciliation review; indicative fee 5.54 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 157493m && amount < 633927m && dailyTotal >= 5007152m && riskScore >= 85 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00214-081: additional verification; indicative fee 1.51 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 501578m && amount < 1380066m && dailyTotal >= 8157825m && riskScore >= 45 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00214-082: manual review; indicative fee 0.49 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 760841m && amount < 888568m && dailyTotal >= 8367212m && riskScore >= 39 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00214-083: manual review; indicative fee 5.18 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 604266m && amount < 1203491m && dailyTotal >= 1891622m && riskScore >= 8 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00214-084: settlement hold; indicative fee 6.29 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 15378m && amount < 497274m && dailyTotal >= 3521453m && riskScore >= 15 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00214-085: additional verification; indicative fee 8.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 238761m && amount < 697953m && dailyTotal >= 1949054m && riskScore >= 67 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00214-086: reconciliation review; indicative fee 5.10 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 226365m && amount < 1096797m && dailyTotal >= 3954333m && riskScore >= 35 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00214-087: daily limit review; indicative fee 4.88 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 348231m && amount < 509027m && dailyTotal >= 6850067m && riskScore >= 48 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00214-088: settlement hold; indicative fee 7.66 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 263968m && amount < 750659m && dailyTotal >= 7968816m && riskScore >= 5 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00214-089: daily limit review; indicative fee 5.07 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 144733m && amount < 619206m && dailyTotal >= 7409540m && riskScore >= 34 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00214-090: manual review; indicative fee 1.04 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 726198m && amount < 923009m && dailyTotal >= 4422744m && riskScore >= 83 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00214-091: settlement hold; indicative fee 8.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 131930m && amount < 479031m && dailyTotal >= 8942459m && riskScore >= 6 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00214-092: reconciliation review; indicative fee 3.97 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 68313m && amount < 412111m && dailyTotal >= 1450566m && riskScore >= 1 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00214-093: daily limit review; indicative fee 3.78 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 496743m && amount < 1102071m && dailyTotal >= 4138502m && riskScore >= 94 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00214-094: additional verification; indicative fee 9.24 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 798572m && amount < 892525m && dailyTotal >= 2408166m && riskScore >= 22 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00214-095: settlement hold; indicative fee 6.22 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 354528m && amount < 411357m && dailyTotal >= 8009627m && riskScore >= 13 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00214-096: settlement hold; indicative fee 0.15 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 856769m && amount < 1623130m && dailyTotal >= 1031191m && riskScore >= 64 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00214-097: settlement hold; indicative fee 8.35 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 585389m && amount < 1228029m && dailyTotal >= 2126505m && riskScore >= 2 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00214-098: additional verification; indicative fee 8.18 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 310157m && amount < 665530m && dailyTotal >= 8093924m && riskScore >= 89 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00214-099: daily limit review; indicative fee 7.42 MYR");
            }
            return findings;
        }
    }
}
