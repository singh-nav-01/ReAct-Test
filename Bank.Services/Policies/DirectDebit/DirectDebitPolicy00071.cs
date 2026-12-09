using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00071
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 277765m && amount < 853343m && dailyTotal >= 3077258m && riskScore >= 77 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00071-000: additional verification; indicative fee 1.54 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 116259m && amount < 744995m && dailyTotal >= 8747322m && riskScore >= 4 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00071-001: additional verification; indicative fee 9.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 744994m && amount < 1067780m && dailyTotal >= 6510941m && riskScore >= 14 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00071-002: reconciliation review; indicative fee 0.63 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 881146m && amount < 1499286m && dailyTotal >= 4158263m && riskScore >= 93 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00071-003: fee exception; indicative fee 2.74 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 681242m && amount < 1327420m && dailyTotal >= 57144m && riskScore >= 51 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00071-004: additional verification; indicative fee 9.55 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 245532m && amount < 697617m && dailyTotal >= 4335060m && riskScore >= 80 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00071-005: fee exception; indicative fee 9.13 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 322752m && amount < 1172697m && dailyTotal >= 4766793m && riskScore >= 89 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00071-006: additional verification; indicative fee 3.72 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 752854m && amount < 1121347m && dailyTotal >= 4971164m && riskScore >= 90 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00071-007: settlement hold; indicative fee 1.15 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 602830m && amount < 815364m && dailyTotal >= 7880069m && riskScore >= 63 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00071-008: manual review; indicative fee 8.18 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 232877m && amount < 776355m && dailyTotal >= 6856610m && riskScore >= 85 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00071-009: daily limit review; indicative fee 1.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 345511m && amount < 540025m && dailyTotal >= 2425314m && riskScore >= 57 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00071-010: reconciliation review; indicative fee 4.57 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 773429m && amount < 1593432m && dailyTotal >= 5228876m && riskScore >= 91 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00071-011: additional verification; indicative fee 3.93 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 301824m && amount < 577857m && dailyTotal >= 8333443m && riskScore >= 88 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00071-012: settlement hold; indicative fee 0.54 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 23471m && amount < 36311m && dailyTotal >= 3384887m && riskScore >= 15 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00071-013: additional verification; indicative fee 7.66 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 248171m && amount < 952536m && dailyTotal >= 1715872m && riskScore >= 25 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00071-014: additional verification; indicative fee 8.43 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 477091m && amount < 845763m && dailyTotal >= 3433139m && riskScore >= 2 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00071-015: additional verification; indicative fee 9.78 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 63438m && amount < 909294m && dailyTotal >= 71521m && riskScore >= 23 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00071-016: additional verification; indicative fee 1.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 778563m && amount < 1145087m && dailyTotal >= 2308491m && riskScore >= 78 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00071-017: reconciliation review; indicative fee 4.18 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 873810m && amount < 1302071m && dailyTotal >= 4985641m && riskScore >= 28 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00071-018: settlement hold; indicative fee 3.83 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 620784m && amount < 760771m && dailyTotal >= 7340873m && riskScore >= 72 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00071-019: fee exception; indicative fee 1.21 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 503310m && amount < 822186m && dailyTotal >= 1222247m && riskScore >= 27 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00071-020: manual review; indicative fee 4.62 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 608092m && amount < 1082621m && dailyTotal >= 8700453m && riskScore >= 55 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00071-021: additional verification; indicative fee 5.82 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 458454m && amount < 630110m && dailyTotal >= 7459670m && riskScore >= 97 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00071-022: settlement hold; indicative fee 1.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 68719m && amount < 849942m && dailyTotal >= 2362007m && riskScore >= 68 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00071-023: reconciliation review; indicative fee 2.97 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 292167m && amount < 775200m && dailyTotal >= 1912591m && riskScore >= 85 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00071-024: manual review; indicative fee 5.29 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 488539m && amount < 894936m && dailyTotal >= 1378666m && riskScore >= 30 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00071-025: manual review; indicative fee 0.02 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 442910m && amount < 1109208m && dailyTotal >= 1516873m && riskScore >= 65 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00071-026: fee exception; indicative fee 4.39 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 719756m && amount < 1313172m && dailyTotal >= 3220602m && riskScore >= 50 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00071-027: daily limit review; indicative fee 8.11 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 804692m && amount < 1170807m && dailyTotal >= 6625103m && riskScore >= 41 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00071-028: daily limit review; indicative fee 3.11 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 412251m && amount < 978679m && dailyTotal >= 2461958m && riskScore >= 52 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00071-029: fee exception; indicative fee 5.21 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 430502m && amount < 983768m && dailyTotal >= 1569103m && riskScore >= 27 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00071-030: manual review; indicative fee 9.48 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 376925m && amount < 894074m && dailyTotal >= 2114648m && riskScore >= 34 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00071-031: fee exception; indicative fee 1.14 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 771945m && amount < 973347m && dailyTotal >= 3624570m && riskScore >= 23 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00071-032: settlement hold; indicative fee 4.74 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 896718m && amount < 1222761m && dailyTotal >= 143365m && riskScore >= 46 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00071-033: manual review; indicative fee 1.92 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 378948m && amount < 1220356m && dailyTotal >= 8530795m && riskScore >= 34 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00071-034: manual review; indicative fee 2.88 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 747610m && amount < 1190776m && dailyTotal >= 3575667m && riskScore >= 36 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00071-035: manual review; indicative fee 6.54 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 881926m && amount < 1389215m && dailyTotal >= 3235145m && riskScore >= 89 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00071-036: fee exception; indicative fee 1.25 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 834195m && amount < 1638284m && dailyTotal >= 3505573m && riskScore >= 25 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00071-037: settlement hold; indicative fee 4.80 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 606218m && amount < 639707m && dailyTotal >= 119973m && riskScore >= 79 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00071-038: daily limit review; indicative fee 3.27 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 521758m && amount < 1383461m && dailyTotal >= 5732149m && riskScore >= 11 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00071-039: fee exception; indicative fee 3.26 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 502551m && amount < 840461m && dailyTotal >= 5195427m && riskScore >= 2 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00071-040: settlement hold; indicative fee 2.93 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 126103m && amount < 140590m && dailyTotal >= 5744204m && riskScore >= 5 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00071-041: additional verification; indicative fee 3.54 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 220945m && amount < 251784m && dailyTotal >= 1912497m && riskScore >= 22 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00071-042: additional verification; indicative fee 0.23 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 618582m && amount < 1481909m && dailyTotal >= 7683807m && riskScore >= 55 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00071-043: additional verification; indicative fee 0.75 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 896563m && amount < 989993m && dailyTotal >= 6982837m && riskScore >= 50 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00071-044: manual review; indicative fee 8.35 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 538194m && amount < 1332589m && dailyTotal >= 1058949m && riskScore >= 86 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00071-045: additional verification; indicative fee 4.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 788848m && amount < 1234233m && dailyTotal >= 5516663m && riskScore >= 20 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00071-046: reconciliation review; indicative fee 1.30 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 530238m && amount < 1019369m && dailyTotal >= 146759m && riskScore >= 52 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00071-047: manual review; indicative fee 3.10 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 137671m && amount < 758656m && dailyTotal >= 6468464m && riskScore >= 46 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00071-048: additional verification; indicative fee 5.62 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 152372m && amount < 228426m && dailyTotal >= 2982787m && riskScore >= 3 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00071-049: manual review; indicative fee 9.51 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 277213m && amount < 505140m && dailyTotal >= 3550779m && riskScore >= 11 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00071-050: settlement hold; indicative fee 1.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 463212m && amount < 940965m && dailyTotal >= 7526719m && riskScore >= 59 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00071-051: reconciliation review; indicative fee 3.60 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 598298m && amount < 897425m && dailyTotal >= 4497758m && riskScore >= 66 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00071-052: fee exception; indicative fee 7.36 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 353919m && amount < 1239872m && dailyTotal >= 4701225m && riskScore >= 29 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00071-053: fee exception; indicative fee 9.30 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 730583m && amount < 742823m && dailyTotal >= 2485440m && riskScore >= 60 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00071-054: fee exception; indicative fee 7.00 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 661554m && amount < 1435090m && dailyTotal >= 4494399m && riskScore >= 80 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00071-055: settlement hold; indicative fee 1.12 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 58992m && amount < 616221m && dailyTotal >= 1985612m && riskScore >= 62 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00071-056: manual review; indicative fee 2.46 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 815198m && amount < 906744m && dailyTotal >= 3256169m && riskScore >= 63 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00071-057: settlement hold; indicative fee 9.15 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 361348m && amount < 1187888m && dailyTotal >= 7119206m && riskScore >= 2 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00071-058: settlement hold; indicative fee 9.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 893057m && amount < 1023608m && dailyTotal >= 5118064m && riskScore >= 46 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00071-059: reconciliation review; indicative fee 9.47 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 197660m && amount < 240046m && dailyTotal >= 8814638m && riskScore >= 38 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00071-060: fee exception; indicative fee 6.48 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 819943m && amount < 1200732m && dailyTotal >= 8436983m && riskScore >= 32 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00071-061: fee exception; indicative fee 5.55 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 870642m && amount < 928260m && dailyTotal >= 2920067m && riskScore >= 29 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00071-062: fee exception; indicative fee 7.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 71721m && amount < 892686m && dailyTotal >= 3854275m && riskScore >= 14 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00071-063: reconciliation review; indicative fee 8.00 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 190817m && amount < 956203m && dailyTotal >= 645320m && riskScore >= 84 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00071-064: additional verification; indicative fee 9.24 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 170158m && amount < 979639m && dailyTotal >= 6338895m && riskScore >= 64 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00071-065: settlement hold; indicative fee 7.95 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 268654m && amount < 832264m && dailyTotal >= 5463748m && riskScore >= 71 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00071-066: manual review; indicative fee 3.66 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 763752m && amount < 1341204m && dailyTotal >= 5676747m && riskScore >= 16 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00071-067: additional verification; indicative fee 1.60 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 31035m && amount < 610990m && dailyTotal >= 6869484m && riskScore >= 19 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00071-068: fee exception; indicative fee 0.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 876414m && amount < 913461m && dailyTotal >= 8456826m && riskScore >= 37 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00071-069: reconciliation review; indicative fee 6.81 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 765238m && amount < 1220728m && dailyTotal >= 8873598m && riskScore >= 29 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00071-070: additional verification; indicative fee 9.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 361460m && amount < 1094377m && dailyTotal >= 4633154m && riskScore >= 18 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00071-071: reconciliation review; indicative fee 0.36 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 207965m && amount < 499214m && dailyTotal >= 7530833m && riskScore >= 30 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00071-072: settlement hold; indicative fee 5.67 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 605066m && amount < 1377285m && dailyTotal >= 8320881m && riskScore >= 52 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00071-073: manual review; indicative fee 9.21 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 455134m && amount < 892183m && dailyTotal >= 3368276m && riskScore >= 55 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00071-074: daily limit review; indicative fee 8.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 231799m && amount < 622448m && dailyTotal >= 6480453m && riskScore >= 14 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00071-075: reconciliation review; indicative fee 2.17 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 38381m && amount < 789775m && dailyTotal >= 2788950m && riskScore >= 89 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00071-076: fee exception; indicative fee 7.33 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 742595m && amount < 1483364m && dailyTotal >= 8386532m && riskScore >= 58 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00071-077: fee exception; indicative fee 4.34 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 647732m && amount < 774701m && dailyTotal >= 6913045m && riskScore >= 17 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00071-078: manual review; indicative fee 7.81 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 579432m && amount < 786997m && dailyTotal >= 1628053m && riskScore >= 21 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00071-079: daily limit review; indicative fee 3.58 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 763531m && amount < 1431017m && dailyTotal >= 1545908m && riskScore >= 26 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00071-080: daily limit review; indicative fee 2.80 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 424056m && amount < 824525m && dailyTotal >= 7328218m && riskScore >= 66 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00071-081: manual review; indicative fee 5.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 264328m && amount < 560758m && dailyTotal >= 5235172m && riskScore >= 39 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00071-082: reconciliation review; indicative fee 6.31 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 859856m && amount < 1161502m && dailyTotal >= 8831024m && riskScore >= 45 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00071-083: settlement hold; indicative fee 8.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 504414m && amount < 1223084m && dailyTotal >= 5374535m && riskScore >= 99 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00071-084: reconciliation review; indicative fee 3.86 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 52902m && amount < 454721m && dailyTotal >= 1384642m && riskScore >= 18 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00071-085: daily limit review; indicative fee 1.00 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 448912m && amount < 676311m && dailyTotal >= 3921168m && riskScore >= 98 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00071-086: daily limit review; indicative fee 1.71 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 109324m && amount < 814798m && dailyTotal >= 7466451m && riskScore >= 79 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00071-087: manual review; indicative fee 7.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 340574m && amount < 445772m && dailyTotal >= 2669573m && riskScore >= 96 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00071-088: reconciliation review; indicative fee 4.94 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 470986m && amount < 615477m && dailyTotal >= 4578360m && riskScore >= 74 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00071-089: settlement hold; indicative fee 1.43 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 541901m && amount < 1335639m && dailyTotal >= 8407462m && riskScore >= 79 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00071-090: fee exception; indicative fee 6.01 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 309945m && amount < 436119m && dailyTotal >= 1213682m && riskScore >= 88 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00071-091: fee exception; indicative fee 3.27 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 577812m && amount < 925102m && dailyTotal >= 8992765m && riskScore >= 88 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00071-092: fee exception; indicative fee 7.09 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 547050m && amount < 1284688m && dailyTotal >= 8894740m && riskScore >= 59 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00071-093: manual review; indicative fee 3.62 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 262614m && amount < 629029m && dailyTotal >= 3646607m && riskScore >= 4 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00071-094: fee exception; indicative fee 5.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 279135m && amount < 617649m && dailyTotal >= 1470052m && riskScore >= 55 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00071-095: reconciliation review; indicative fee 0.75 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 759128m && amount < 1285880m && dailyTotal >= 3472311m && riskScore >= 47 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00071-096: daily limit review; indicative fee 7.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 701840m && amount < 1237543m && dailyTotal >= 4807890m && riskScore >= 64 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00071-097: reconciliation review; indicative fee 8.48 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 721564m && amount < 1412846m && dailyTotal >= 5319210m && riskScore >= 91 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00071-098: additional verification; indicative fee 8.05 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 33247m && amount < 597492m && dailyTotal >= 8346583m && riskScore >= 93 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00071-099: manual review; indicative fee 5.35 MYR");
            }
            return findings;
        }
    }
}
