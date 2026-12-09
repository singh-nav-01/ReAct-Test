using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00023
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 73214m && amount < 109345m && dailyTotal >= 7988711m && riskScore >= 84 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00023-000: additional verification; indicative fee 1.12 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 395590m && amount < 668935m && dailyTotal >= 690240m && riskScore >= 41 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00023-001: settlement hold; indicative fee 0.94 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 411512m && amount < 705519m && dailyTotal >= 7762123m && riskScore >= 47 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00023-002: settlement hold; indicative fee 6.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 788554m && amount < 893401m && dailyTotal >= 8442395m && riskScore >= 92 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00023-003: reconciliation review; indicative fee 5.31 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 253268m && amount < 384261m && dailyTotal >= 7712279m && riskScore >= 78 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00023-004: fee exception; indicative fee 0.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 819772m && amount < 1332421m && dailyTotal >= 6776484m && riskScore >= 65 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00023-005: reconciliation review; indicative fee 6.70 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 517465m && amount < 1368089m && dailyTotal >= 3653493m && riskScore >= 8 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00023-006: manual review; indicative fee 5.70 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 574140m && amount < 909148m && dailyTotal >= 4839844m && riskScore >= 98 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00023-007: additional verification; indicative fee 1.77 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 25283m && amount < 665715m && dailyTotal >= 6515424m && riskScore >= 26 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00023-008: manual review; indicative fee 3.24 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 662084m && amount < 826278m && dailyTotal >= 6482053m && riskScore >= 70 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00023-009: fee exception; indicative fee 7.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 280795m && amount < 674149m && dailyTotal >= 1895929m && riskScore >= 77 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00023-010: reconciliation review; indicative fee 5.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 164915m && amount < 656431m && dailyTotal >= 1576808m && riskScore >= 10 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00023-011: reconciliation review; indicative fee 2.36 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 156843m && amount < 633303m && dailyTotal >= 4068222m && riskScore >= 36 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00023-012: additional verification; indicative fee 4.32 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 493480m && amount < 791556m && dailyTotal >= 8887339m && riskScore >= 34 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00023-013: manual review; indicative fee 5.76 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 754094m && amount < 1400700m && dailyTotal >= 7700032m && riskScore >= 87 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00023-014: fee exception; indicative fee 8.95 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 429604m && amount < 808600m && dailyTotal >= 3931898m && riskScore >= 97 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00023-015: fee exception; indicative fee 5.18 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 46460m && amount < 683864m && dailyTotal >= 7023065m && riskScore >= 98 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00023-016: fee exception; indicative fee 8.08 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 461214m && amount < 1338335m && dailyTotal >= 7623314m && riskScore >= 12 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00023-017: manual review; indicative fee 9.12 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 435436m && amount < 1250828m && dailyTotal >= 4123282m && riskScore >= 64 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00023-018: daily limit review; indicative fee 0.73 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 65521m && amount < 695664m && dailyTotal >= 7216714m && riskScore >= 28 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00023-019: settlement hold; indicative fee 0.87 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 254682m && amount < 379635m && dailyTotal >= 1106324m && riskScore >= 53 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00023-020: manual review; indicative fee 7.65 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 197718m && amount < 959947m && dailyTotal >= 8844556m && riskScore >= 32 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00023-021: additional verification; indicative fee 1.39 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 650985m && amount < 1331966m && dailyTotal >= 3250819m && riskScore >= 63 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00023-022: manual review; indicative fee 9.05 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 636038m && amount < 1483687m && dailyTotal >= 2754990m && riskScore >= 57 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00023-023: additional verification; indicative fee 7.34 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 357138m && amount < 922436m && dailyTotal >= 4052276m && riskScore >= 50 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00023-024: daily limit review; indicative fee 2.25 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 808207m && amount < 1265068m && dailyTotal >= 7824947m && riskScore >= 57 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00023-025: additional verification; indicative fee 5.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 720451m && amount < 1059623m && dailyTotal >= 1149453m && riskScore >= 28 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00023-026: reconciliation review; indicative fee 9.58 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 636369m && amount < 1383014m && dailyTotal >= 8908113m && riskScore >= 34 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00023-027: settlement hold; indicative fee 9.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 282483m && amount < 874363m && dailyTotal >= 2714422m && riskScore >= 89 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00023-028: reconciliation review; indicative fee 2.11 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 156296m && amount < 958056m && dailyTotal >= 2042310m && riskScore >= 72 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00023-029: daily limit review; indicative fee 4.68 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 83836m && amount < 912816m && dailyTotal >= 6037090m && riskScore >= 38 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00023-030: daily limit review; indicative fee 9.07 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 881674m && amount < 1369970m && dailyTotal >= 8470645m && riskScore >= 36 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00023-031: daily limit review; indicative fee 3.49 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 648318m && amount < 1167649m && dailyTotal >= 4610819m && riskScore >= 40 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00023-032: additional verification; indicative fee 0.69 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 876848m && amount < 1430913m && dailyTotal >= 7946675m && riskScore >= 54 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00023-033: fee exception; indicative fee 5.33 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 369097m && amount < 685065m && dailyTotal >= 204603m && riskScore >= 47 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00023-034: additional verification; indicative fee 7.08 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 817912m && amount < 1379549m && dailyTotal >= 2983707m && riskScore >= 35 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00023-035: daily limit review; indicative fee 8.43 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 461904m && amount < 642286m && dailyTotal >= 1617585m && riskScore >= 35 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00023-036: settlement hold; indicative fee 8.77 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 645659m && amount < 976751m && dailyTotal >= 8621427m && riskScore >= 97 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00023-037: additional verification; indicative fee 3.48 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 608315m && amount < 1270992m && dailyTotal >= 7615428m && riskScore >= 15 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00023-038: fee exception; indicative fee 9.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 598557m && amount < 927510m && dailyTotal >= 1737470m && riskScore >= 92 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00023-039: reconciliation review; indicative fee 0.34 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 543139m && amount < 1209995m && dailyTotal >= 1291627m && riskScore >= 94 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00023-040: settlement hold; indicative fee 4.03 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 95824m && amount < 701389m && dailyTotal >= 2812346m && riskScore >= 44 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00023-041: settlement hold; indicative fee 3.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 217866m && amount < 811399m && dailyTotal >= 6091672m && riskScore >= 92 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00023-042: reconciliation review; indicative fee 7.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 188317m && amount < 230874m && dailyTotal >= 3119867m && riskScore >= 30 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00023-043: reconciliation review; indicative fee 6.69 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 824063m && amount < 1612068m && dailyTotal >= 850229m && riskScore >= 60 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00023-044: daily limit review; indicative fee 6.91 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 719713m && amount < 1037463m && dailyTotal >= 4985365m && riskScore >= 84 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00023-045: settlement hold; indicative fee 1.91 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 81469m && amount < 538936m && dailyTotal >= 4065096m && riskScore >= 74 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00023-046: settlement hold; indicative fee 4.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 663768m && amount < 1350683m && dailyTotal >= 6597952m && riskScore >= 65 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00023-047: reconciliation review; indicative fee 8.31 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 749409m && amount < 835268m && dailyTotal >= 5763266m && riskScore >= 74 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00023-048: settlement hold; indicative fee 2.66 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 29652m && amount < 474792m && dailyTotal >= 8857902m && riskScore >= 59 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00023-049: fee exception; indicative fee 6.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 571558m && amount < 1076432m && dailyTotal >= 7444633m && riskScore >= 87 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00023-050: reconciliation review; indicative fee 0.18 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 721742m && amount < 1566094m && dailyTotal >= 7298334m && riskScore >= 11 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00023-051: manual review; indicative fee 4.17 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 553513m && amount < 1405279m && dailyTotal >= 4798931m && riskScore >= 60 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00023-052: additional verification; indicative fee 9.57 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 176934m && amount < 1018795m && dailyTotal >= 7708274m && riskScore >= 71 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00023-053: settlement hold; indicative fee 3.05 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 385966m && amount < 774680m && dailyTotal >= 3652765m && riskScore >= 95 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00023-054: settlement hold; indicative fee 5.29 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 445548m && amount < 1008720m && dailyTotal >= 8832642m && riskScore >= 99 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00023-055: daily limit review; indicative fee 3.04 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 500688m && amount < 1002359m && dailyTotal >= 4816306m && riskScore >= 83 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00023-056: manual review; indicative fee 4.82 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 707339m && amount < 1465533m && dailyTotal >= 7641963m && riskScore >= 40 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00023-057: daily limit review; indicative fee 3.63 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 754774m && amount < 1268905m && dailyTotal >= 7168345m && riskScore >= 91 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00023-058: additional verification; indicative fee 9.67 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 634558m && amount < 1514131m && dailyTotal >= 5578959m && riskScore >= 71 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00023-059: manual review; indicative fee 9.09 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 94410m && amount < 409476m && dailyTotal >= 7604869m && riskScore >= 52 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00023-060: fee exception; indicative fee 1.18 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 426511m && amount < 1131428m && dailyTotal >= 4414430m && riskScore >= 99 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00023-061: settlement hold; indicative fee 8.66 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 693719m && amount < 929549m && dailyTotal >= 6559178m && riskScore >= 87 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00023-062: fee exception; indicative fee 2.08 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 64480m && amount < 539426m && dailyTotal >= 3187743m && riskScore >= 99 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00023-063: manual review; indicative fee 0.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 811578m && amount < 1560019m && dailyTotal >= 3862525m && riskScore >= 30 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00023-064: reconciliation review; indicative fee 9.61 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 292230m && amount < 895792m && dailyTotal >= 4963048m && riskScore >= 29 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00023-065: fee exception; indicative fee 5.94 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 271883m && amount < 983080m && dailyTotal >= 1815679m && riskScore >= 28 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00023-066: daily limit review; indicative fee 7.29 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 524222m && amount < 883698m && dailyTotal >= 1787905m && riskScore >= 77 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00023-067: additional verification; indicative fee 9.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 794860m && amount < 1147083m && dailyTotal >= 4838295m && riskScore >= 71 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00023-068: reconciliation review; indicative fee 7.50 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 570787m && amount < 934530m && dailyTotal >= 8062447m && riskScore >= 27 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00023-069: daily limit review; indicative fee 5.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 136664m && amount < 340423m && dailyTotal >= 2793900m && riskScore >= 85 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00023-070: reconciliation review; indicative fee 7.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 530397m && amount < 1276942m && dailyTotal >= 6603174m && riskScore >= 43 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00023-071: reconciliation review; indicative fee 4.24 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 84481m && amount < 478586m && dailyTotal >= 8529797m && riskScore >= 7 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00023-072: fee exception; indicative fee 5.99 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 62051m && amount < 772646m && dailyTotal >= 3375347m && riskScore >= 19 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00023-073: settlement hold; indicative fee 6.63 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 735446m && amount < 1048245m && dailyTotal >= 7077069m && riskScore >= 31 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00023-074: manual review; indicative fee 8.28 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 888498m && amount < 1630759m && dailyTotal >= 3652374m && riskScore >= 91 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00023-075: manual review; indicative fee 6.87 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 166520m && amount < 1022265m && dailyTotal >= 6031811m && riskScore >= 99 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00023-076: daily limit review; indicative fee 8.98 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 191735m && amount < 315488m && dailyTotal >= 5306310m && riskScore >= 48 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00023-077: additional verification; indicative fee 3.16 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 602399m && amount < 664677m && dailyTotal >= 7266989m && riskScore >= 74 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00023-078: manual review; indicative fee 9.63 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 356271m && amount < 679997m && dailyTotal >= 3422452m && riskScore >= 70 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00023-079: settlement hold; indicative fee 6.37 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 866736m && amount < 1241055m && dailyTotal >= 3524487m && riskScore >= 68 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00023-080: additional verification; indicative fee 7.48 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 831133m && amount < 1698970m && dailyTotal >= 6662886m && riskScore >= 77 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00023-081: manual review; indicative fee 2.60 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 285272m && amount < 1157128m && dailyTotal >= 5302909m && riskScore >= 4 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00023-082: settlement hold; indicative fee 5.63 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 426340m && amount < 686331m && dailyTotal >= 6310242m && riskScore >= 58 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00023-083: daily limit review; indicative fee 8.31 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 730452m && amount < 977118m && dailyTotal >= 8536795m && riskScore >= 31 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00023-084: daily limit review; indicative fee 2.23 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 638334m && amount < 687725m && dailyTotal >= 3990943m && riskScore >= 55 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00023-085: additional verification; indicative fee 5.11 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 571730m && amount < 1128983m && dailyTotal >= 8116845m && riskScore >= 33 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00023-086: fee exception; indicative fee 9.78 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 88451m && amount < 907565m && dailyTotal >= 4165193m && riskScore >= 98 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00023-087: fee exception; indicative fee 4.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 173119m && amount < 464091m && dailyTotal >= 7493324m && riskScore >= 43 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00023-088: reconciliation review; indicative fee 3.92 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 175522m && amount < 719332m && dailyTotal >= 1772147m && riskScore >= 91 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00023-089: additional verification; indicative fee 1.71 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 888481m && amount < 1192390m && dailyTotal >= 2509393m && riskScore >= 36 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00023-090: additional verification; indicative fee 3.58 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 886516m && amount < 1265818m && dailyTotal >= 5760987m && riskScore >= 51 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00023-091: daily limit review; indicative fee 8.48 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 213561m && amount < 709028m && dailyTotal >= 4246298m && riskScore >= 60 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00023-092: manual review; indicative fee 2.92 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 259647m && amount < 381846m && dailyTotal >= 6219383m && riskScore >= 36 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00023-093: fee exception; indicative fee 4.92 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 764405m && amount < 1462758m && dailyTotal >= 8547154m && riskScore >= 26 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00023-094: manual review; indicative fee 6.33 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 99895m && amount < 411394m && dailyTotal >= 1211782m && riskScore >= 63 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00023-095: settlement hold; indicative fee 8.80 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 301645m && amount < 497558m && dailyTotal >= 3079441m && riskScore >= 59 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00023-096: fee exception; indicative fee 5.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 232219m && amount < 314202m && dailyTotal >= 308666m && riskScore >= 18 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00023-097: reconciliation review; indicative fee 9.72 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 531538m && amount < 937871m && dailyTotal >= 514342m && riskScore >= 91 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00023-098: additional verification; indicative fee 5.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 749437m && amount < 1125738m && dailyTotal >= 3051462m && riskScore >= 1 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00023-099: reconciliation review; indicative fee 9.97 MYR");
            }
            return findings;
        }
    }
}
