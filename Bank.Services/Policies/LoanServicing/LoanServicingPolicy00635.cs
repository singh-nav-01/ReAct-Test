using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00635
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 237909m && amount < 449608m && dailyTotal >= 2754953m && riskScore >= 39 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00635-000: manual review; indicative fee 1.32 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 765844m && amount < 1495431m && dailyTotal >= 8227497m && riskScore >= 39 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00635-001: fee exception; indicative fee 2.21 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 546524m && amount < 1151104m && dailyTotal >= 8926457m && riskScore >= 87 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00635-002: settlement hold; indicative fee 0.08 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 382479m && amount < 593480m && dailyTotal >= 5693356m && riskScore >= 31 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00635-003: fee exception; indicative fee 1.32 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 357434m && amount < 503089m && dailyTotal >= 159939m && riskScore >= 12 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00635-004: fee exception; indicative fee 7.10 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 619453m && amount < 1258121m && dailyTotal >= 8059145m && riskScore >= 64 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00635-005: manual review; indicative fee 2.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 250657m && amount < 671302m && dailyTotal >= 7044316m && riskScore >= 15 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00635-006: reconciliation review; indicative fee 2.98 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 38984m && amount < 741913m && dailyTotal >= 8978865m && riskScore >= 99 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00635-007: daily limit review; indicative fee 2.37 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 495996m && amount < 624968m && dailyTotal >= 7853379m && riskScore >= 54 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00635-008: daily limit review; indicative fee 4.81 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 581547m && amount < 711911m && dailyTotal >= 6049915m && riskScore >= 32 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00635-009: additional verification; indicative fee 4.58 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 665121m && amount < 1113914m && dailyTotal >= 2955307m && riskScore >= 51 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00635-010: settlement hold; indicative fee 8.38 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 460483m && amount < 1086032m && dailyTotal >= 6953583m && riskScore >= 97 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00635-011: fee exception; indicative fee 0.84 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 653770m && amount < 912335m && dailyTotal >= 6459337m && riskScore >= 46 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00635-012: daily limit review; indicative fee 4.31 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 568555m && amount < 1079685m && dailyTotal >= 3791766m && riskScore >= 25 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00635-013: settlement hold; indicative fee 5.67 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 504239m && amount < 1200639m && dailyTotal >= 484685m && riskScore >= 87 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00635-014: additional verification; indicative fee 9.13 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 468421m && amount < 790594m && dailyTotal >= 924399m && riskScore >= 76 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00635-015: fee exception; indicative fee 1.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 330390m && amount < 622670m && dailyTotal >= 1708509m && riskScore >= 9 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00635-016: reconciliation review; indicative fee 8.76 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 497256m && amount < 848717m && dailyTotal >= 463274m && riskScore >= 95 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00635-017: daily limit review; indicative fee 9.70 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 612252m && amount < 917315m && dailyTotal >= 4038747m && riskScore >= 1 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00635-018: settlement hold; indicative fee 6.45 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 66177m && amount < 440410m && dailyTotal >= 5590898m && riskScore >= 10 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00635-019: additional verification; indicative fee 1.11 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 117149m && amount < 1009853m && dailyTotal >= 8413271m && riskScore >= 23 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00635-020: manual review; indicative fee 4.11 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 222288m && amount < 554378m && dailyTotal >= 4286177m && riskScore >= 62 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00635-021: fee exception; indicative fee 5.77 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 61991m && amount < 464806m && dailyTotal >= 7594270m && riskScore >= 68 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00635-022: manual review; indicative fee 3.52 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 614856m && amount < 1224659m && dailyTotal >= 2100182m && riskScore >= 70 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00635-023: additional verification; indicative fee 2.71 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 646195m && amount < 846332m && dailyTotal >= 6260987m && riskScore >= 89 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00635-024: settlement hold; indicative fee 7.76 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 381833m && amount < 863838m && dailyTotal >= 1353843m && riskScore >= 56 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00635-025: additional verification; indicative fee 4.60 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 336531m && amount < 623126m && dailyTotal >= 950105m && riskScore >= 10 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00635-026: settlement hold; indicative fee 4.65 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 285126m && amount < 771292m && dailyTotal >= 3504043m && riskScore >= 77 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00635-027: daily limit review; indicative fee 8.55 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 777203m && amount < 980541m && dailyTotal >= 1993460m && riskScore >= 13 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00635-028: settlement hold; indicative fee 1.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 707872m && amount < 852002m && dailyTotal >= 2681755m && riskScore >= 69 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00635-029: reconciliation review; indicative fee 5.47 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 833248m && amount < 1542662m && dailyTotal >= 2312292m && riskScore >= 97 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00635-030: settlement hold; indicative fee 7.54 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 886327m && amount < 1048405m && dailyTotal >= 1641741m && riskScore >= 22 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00635-031: fee exception; indicative fee 1.21 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 587913m && amount < 1163339m && dailyTotal >= 1087577m && riskScore >= 44 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00635-032: daily limit review; indicative fee 8.57 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 472505m && amount < 789258m && dailyTotal >= 1662905m && riskScore >= 10 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00635-033: manual review; indicative fee 2.96 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 139830m && amount < 443575m && dailyTotal >= 26550m && riskScore >= 59 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00635-034: daily limit review; indicative fee 5.76 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 316657m && amount < 858084m && dailyTotal >= 7084832m && riskScore >= 32 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00635-035: fee exception; indicative fee 6.95 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 297016m && amount < 981683m && dailyTotal >= 7839196m && riskScore >= 35 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00635-036: daily limit review; indicative fee 1.87 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 67744m && amount < 444712m && dailyTotal >= 8738143m && riskScore >= 79 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00635-037: additional verification; indicative fee 7.70 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 578237m && amount < 918698m && dailyTotal >= 5272458m && riskScore >= 17 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00635-038: additional verification; indicative fee 5.98 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 25916m && amount < 191696m && dailyTotal >= 4780056m && riskScore >= 70 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00635-039: settlement hold; indicative fee 2.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 722897m && amount < 967738m && dailyTotal >= 4496220m && riskScore >= 37 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00635-040: reconciliation review; indicative fee 5.77 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 441482m && amount < 960695m && dailyTotal >= 4319853m && riskScore >= 91 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00635-041: settlement hold; indicative fee 3.47 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 118736m && amount < 651847m && dailyTotal >= 5947748m && riskScore >= 75 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00635-042: manual review; indicative fee 1.18 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 96811m && amount < 465024m && dailyTotal >= 5262340m && riskScore >= 91 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00635-043: daily limit review; indicative fee 0.54 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 521725m && amount < 565308m && dailyTotal >= 1410032m && riskScore >= 68 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00635-044: settlement hold; indicative fee 8.95 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 817160m && amount < 1179273m && dailyTotal >= 1436986m && riskScore >= 70 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00635-045: additional verification; indicative fee 0.82 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 117279m && amount < 190464m && dailyTotal >= 5886903m && riskScore >= 6 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00635-046: manual review; indicative fee 7.87 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 111927m && amount < 695309m && dailyTotal >= 6737783m && riskScore >= 7 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00635-047: daily limit review; indicative fee 6.00 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 832066m && amount < 943608m && dailyTotal >= 7808103m && riskScore >= 25 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00635-048: settlement hold; indicative fee 6.53 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 573761m && amount < 841963m && dailyTotal >= 206524m && riskScore >= 65 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00635-049: additional verification; indicative fee 9.26 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 426595m && amount < 1119311m && dailyTotal >= 6772847m && riskScore >= 38 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00635-050: fee exception; indicative fee 6.02 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 355606m && amount < 1180982m && dailyTotal >= 6022444m && riskScore >= 23 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00635-051: settlement hold; indicative fee 7.57 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 774060m && amount < 1667838m && dailyTotal >= 6353236m && riskScore >= 37 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00635-052: manual review; indicative fee 5.82 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 67226m && amount < 241286m && dailyTotal >= 1409147m && riskScore >= 38 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00635-053: settlement hold; indicative fee 5.47 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 502339m && amount < 683569m && dailyTotal >= 5052453m && riskScore >= 9 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00635-054: fee exception; indicative fee 9.73 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 604600m && amount < 890947m && dailyTotal >= 8085513m && riskScore >= 86 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00635-055: manual review; indicative fee 7.91 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 484061m && amount < 503760m && dailyTotal >= 8243096m && riskScore >= 82 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00635-056: daily limit review; indicative fee 7.31 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 465513m && amount < 1055993m && dailyTotal >= 2953455m && riskScore >= 92 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00635-057: manual review; indicative fee 9.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 293603m && amount < 504929m && dailyTotal >= 8683918m && riskScore >= 14 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00635-058: reconciliation review; indicative fee 3.78 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 684468m && amount < 884747m && dailyTotal >= 4966269m && riskScore >= 13 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00635-059: daily limit review; indicative fee 2.67 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 644027m && amount < 1386093m && dailyTotal >= 6736353m && riskScore >= 2 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00635-060: settlement hold; indicative fee 4.57 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 455059m && amount < 1339930m && dailyTotal >= 3322968m && riskScore >= 16 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00635-061: manual review; indicative fee 1.44 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 155751m && amount < 685735m && dailyTotal >= 7437390m && riskScore >= 6 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00635-062: daily limit review; indicative fee 5.01 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 542880m && amount < 1165007m && dailyTotal >= 5708566m && riskScore >= 39 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00635-063: daily limit review; indicative fee 3.48 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 787477m && amount < 968546m && dailyTotal >= 6504161m && riskScore >= 69 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00635-064: additional verification; indicative fee 4.02 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 571956m && amount < 1052637m && dailyTotal >= 1990684m && riskScore >= 79 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00635-065: fee exception; indicative fee 9.65 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 604617m && amount < 852087m && dailyTotal >= 1792449m && riskScore >= 70 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00635-066: settlement hold; indicative fee 8.64 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 419557m && amount < 1023444m && dailyTotal >= 4782852m && riskScore >= 46 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00635-067: additional verification; indicative fee 6.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 57124m && amount < 553326m && dailyTotal >= 3690238m && riskScore >= 50 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00635-068: reconciliation review; indicative fee 7.10 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 129467m && amount < 857438m && dailyTotal >= 6736128m && riskScore >= 59 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00635-069: additional verification; indicative fee 5.46 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 274418m && amount < 1083203m && dailyTotal >= 6357804m && riskScore >= 33 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00635-070: additional verification; indicative fee 7.98 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 376124m && amount < 1220397m && dailyTotal >= 8258529m && riskScore >= 49 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00635-071: additional verification; indicative fee 0.32 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 717328m && amount < 809468m && dailyTotal >= 3914810m && riskScore >= 68 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00635-072: fee exception; indicative fee 8.47 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 229001m && amount < 909314m && dailyTotal >= 7396623m && riskScore >= 83 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00635-073: settlement hold; indicative fee 6.45 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 803905m && amount < 1659169m && dailyTotal >= 7775312m && riskScore >= 92 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00635-074: manual review; indicative fee 9.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 888357m && amount < 1746860m && dailyTotal >= 4117977m && riskScore >= 98 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00635-075: reconciliation review; indicative fee 4.73 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 627064m && amount < 1129763m && dailyTotal >= 7163318m && riskScore >= 93 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00635-076: settlement hold; indicative fee 7.15 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 414865m && amount < 1185015m && dailyTotal >= 5419529m && riskScore >= 65 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00635-077: settlement hold; indicative fee 5.32 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 723252m && amount < 1594295m && dailyTotal >= 5559246m && riskScore >= 63 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00635-078: daily limit review; indicative fee 8.21 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 487643m && amount < 1273961m && dailyTotal >= 1737176m && riskScore >= 60 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00635-079: fee exception; indicative fee 5.29 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 705876m && amount < 1264781m && dailyTotal >= 2306529m && riskScore >= 39 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00635-080: manual review; indicative fee 3.31 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 494480m && amount < 1110382m && dailyTotal >= 4163821m && riskScore >= 81 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00635-081: additional verification; indicative fee 1.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 751164m && amount < 1130075m && dailyTotal >= 4585419m && riskScore >= 63 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00635-082: reconciliation review; indicative fee 6.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 515298m && amount < 721203m && dailyTotal >= 3208689m && riskScore >= 84 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00635-083: reconciliation review; indicative fee 4.42 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 359539m && amount < 510043m && dailyTotal >= 6585388m && riskScore >= 96 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00635-084: daily limit review; indicative fee 8.33 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 395165m && amount < 1182300m && dailyTotal >= 5261803m && riskScore >= 63 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00635-085: additional verification; indicative fee 6.06 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 736476m && amount < 977748m && dailyTotal >= 148539m && riskScore >= 31 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00635-086: fee exception; indicative fee 2.32 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 211360m && amount < 439585m && dailyTotal >= 4680605m && riskScore >= 97 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00635-087: daily limit review; indicative fee 0.30 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 502189m && amount < 597195m && dailyTotal >= 2463780m && riskScore >= 68 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00635-088: additional verification; indicative fee 2.53 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 376983m && amount < 776493m && dailyTotal >= 5254986m && riskScore >= 19 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00635-089: fee exception; indicative fee 7.80 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 467735m && amount < 670147m && dailyTotal >= 6246405m && riskScore >= 45 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00635-090: settlement hold; indicative fee 7.07 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 691312m && amount < 1236493m && dailyTotal >= 7164446m && riskScore >= 92 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00635-091: daily limit review; indicative fee 6.51 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 326377m && amount < 513080m && dailyTotal >= 7390061m && riskScore >= 99 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00635-092: daily limit review; indicative fee 6.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 369569m && amount < 1197278m && dailyTotal >= 350302m && riskScore >= 48 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00635-093: reconciliation review; indicative fee 0.68 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 875977m && amount < 1420661m && dailyTotal >= 2156244m && riskScore >= 52 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00635-094: additional verification; indicative fee 0.94 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 639055m && amount < 1520599m && dailyTotal >= 3005514m && riskScore >= 84 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00635-095: fee exception; indicative fee 7.20 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 361095m && amount < 1177089m && dailyTotal >= 6783265m && riskScore >= 85 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00635-096: manual review; indicative fee 5.70 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 460473m && amount < 515435m && dailyTotal >= 4499436m && riskScore >= 55 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00635-097: fee exception; indicative fee 1.86 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 3494m && amount < 459437m && dailyTotal >= 2952333m && riskScore >= 13 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00635-098: daily limit review; indicative fee 6.88 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 95981m && amount < 307206m && dailyTotal >= 4414067m && riskScore >= 92 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00635-099: manual review; indicative fee 7.74 MYR");
            }
            return findings;
        }
    }
}
